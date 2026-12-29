using UnityEngine;
using Leopotam.Ecs;
using System.Collections.Generic;

public class HealthTravelerGenerationSystem : Injects, IEcsInitSystem, IEcsRunSystem
{
    private EcsFilter<TravelerComponent>.Exclude<HealthComponent> _travelersFilter;
    private DiseasesConfig _diseasesConfig;
    private System.Random _rng;
    private readonly Dictionary<Symptom, BodyZone[]> _zones = new Dictionary<Symptom, BodyZone[]>();
    private readonly List<Symptom> _symptomBuffer = new List<Symptom>();
    private readonly Dictionary<BodyZone, Symptom> _occupiedZones = new Dictionary<BodyZone, Symptom>();
    private readonly HashSet<BodyZone> _checkedZones = new HashSet<BodyZone>();

    public void Init()
    {
        _diseasesConfig = GameConfig.DiseasesConfig;
        _rng = new System.Random(GameConfig.CommonConfig.Seed);

        if (_diseasesConfig.Symptoms == null) return;
        foreach (SymptomInfo info in _diseasesConfig.Symptoms)
            if (info.Zones != null && info.Zones.Length > 0)
                _zones[info.Symptom] = info.Zones;
    }

    public void Run()
    {
        foreach (int i in _travelersFilter)
        {
            var travelerEntity = _travelersFilter.GetEntity(i);
            GenerateHealthTraveler(travelerEntity);
#if DEV_OVERLAY
            LogHealth(travelerEntity);
#endif
        }
    }

    private void GenerateHealthTraveler(EcsEntity travelerEntity)
    {
        ref var healthComp = ref travelerEntity.Get<HealthComponent>();
        if (_rng.NextDouble() < _diseasesConfig.SickChance && SetDisease(ref healthComp))
            return;

        SetHealthState(ref healthComp);
    }

    private void SetHealthState(ref HealthComponent healthComp)
    {
        if (_rng.NextDouble() >= _diseasesConfig.ConditionChance) return;

        float totalWeight = _diseasesConfig.ConditionsGetTotalWeight();
        if (totalWeight <= 0) return;

        double rouletteCondition = _rng.NextDouble() * totalWeight;
        float rouletteSum = 0;
        foreach (ConditionEntry condition in _diseasesConfig.Conditions)
        {
            if (condition.Weight <= 0) continue;
            rouletteSum += condition.Weight;
            if (rouletteSum <= rouletteCondition) continue;

            healthComp.Condition = condition.Condition;
            healthComp.UrineColor = condition.UrineColor;
            SetSymptomAtBodyZone(condition.Symptoms, healthComp.Symptoms);
            return;
        }
    }

    private bool SetDisease(ref HealthComponent healthComp)
    {
        int day = RealtimeData.CurrentDay;
        float totalWeight = _diseasesConfig.DiseaseGetTotalWeight(day);
        if (totalWeight <= 0) return false;

        double rouletteDisease = _rng.NextDouble() * totalWeight;
        float diseaseRouletteSum = 0;
        foreach (DiseaseInfo disease in _diseasesConfig.Diseases)
        {
            if (!disease.IsAvailable(day)) continue;
            diseaseRouletteSum += disease.Weight;
            if (diseaseRouletteSum <= rouletteDisease) continue;

            float stagesWeightSum = 0;
            foreach (StageInfo stage in disease.Stages)
                if (stage.Weight > 0) stagesWeightSum += stage.Weight;

            double rouletteStage = _rng.NextDouble() * stagesWeightSum;
            float stageRouletteSum = 0;
            foreach (StageInfo stage in disease.Stages)
            {
                if (stage.Weight <= 0) continue;
                stageRouletteSum += stage.Weight;
                if (stageRouletteSum <= rouletteStage) continue;

                healthComp.Disease = disease.Disease;
                healthComp.DiseaseStage = stage.Stage;
                healthComp.UrineColor = stage.UrineColor;
                SetSymptomAtBodyZone(stage.OtherSymptoms, healthComp.Symptoms);
                return true;
            }
        }
        return false;
    }

    private void SetSymptomAtBodyZone(Symptom[] symptoms, Dictionary<Symptom, BodyZone> target)
    {
        if (symptoms == null || symptoms.Length == 0) return;

        int[] limits = _diseasesConfig.SymptomsPerDay;
        int count = limits == null || limits.Length == 0
            ? symptoms.Length
            : limits[Mathf.Clamp(RealtimeData.CurrentDay - 1, 0, limits.Length - 1)];

        _symptomBuffer.Clear();
        _occupiedZones.Clear();
        foreach (Symptom symptom in symptoms)
            if (_zones.ContainsKey(symptom) && !_symptomBuffer.Contains(symptom))
                _symptomBuffer.Add(symptom);

        while (_occupiedZones.Count < count && _symptomBuffer.Count > 0)
        {
            int index = _rng.Next(_symptomBuffer.Count);
            Symptom symptom = _symptomBuffer[index];
            _symptomBuffer.RemoveAt(index);

            _checkedZones.Clear();
            TryAssignZone(symptom);
        }

        foreach (var pair in _occupiedZones)
            target.Add(pair.Value, pair.Key);
    }

    private bool TryAssignZone(Symptom symptom)
    {
        BodyZone[] zones = _zones[symptom];
        int start = _rng.Next(zones.Length);
        for (int i = 0; i < zones.Length; i++)
        {
            BodyZone zone = zones[(start + i) % zones.Length];
            if (!_checkedZones.Add(zone)) continue;

            // Если зона занята, пробуем перенести предыдущий симптом в другую допустимую зону.
            if (_occupiedZones.TryGetValue(zone, out Symptom previous) && !TryAssignZone(previous))
                continue;

            _occupiedZones[zone] = symptom;
            return true;
        }
        return false;
    }

#if DEV_OVERLAY
    private void LogHealth(EcsEntity travelerEntity)
    {
        ref var traveler = ref travelerEntity.Get<TravelerComponent>();
        ref var health = ref travelerEntity.Get<HealthComponent>();
        var builder = new System.Text.StringBuilder();
        string index = travelerEntity.Has<QueuedFlag>() ? $" {travelerEntity.Get<QueuedFlag>().QueueIndex}" : "";
        builder.AppendLine($"[TRAVELER{index}] {traveler.FirstName} {traveler.LastName} | Day: {RealtimeData.CurrentDay}");
        builder.AppendLine($"  Disease: {health.Disease} | Stage: {health.DiseaseStage} | Condition: {health.Condition} | Urine: {health.UrineColor}");
        builder.AppendLine($"  Symptoms: {health.Symptoms.Count}");
        foreach (var pair in health.Symptoms)
            builder.AppendLine($"    {pair.Key} -> {pair.Value}");

        Debug.Log(builder.ToString());
    }
#endif
}
