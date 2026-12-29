using UnityEngine;

[CreateAssetMenu(fileName = "DiseasesConfig", menuName = "Configs/DiseasesConfig")]
public class DiseasesConfig : ScriptableObject
{
    [Range(0, 1)] public float SickChance;
    [Range(0, 1)] public float ConditionChance;
    [Tooltip("Index 0 is day 1. The last limit repeats. Leave empty to use all available symptoms.")]
    public int[] SymptomsPerDay;

    public SymptomInfo[] Symptoms;
    public DiseaseInfo[] Diseases;
    public ConditionEntry[] Conditions;

    public float DiseaseGetTotalWeight(int currentDay)
    {
        if (Diseases == null) return 0;
        float totalWeight = 0;
        foreach (DiseaseInfo disease in Diseases)
        {
            if (!disease.IsAvailable(currentDay)) continue;
            totalWeight += disease.Weight;
        }
        return totalWeight;
    }

    public float ConditionsGetTotalWeight()
    {
        if (Conditions == null) return 0;
        float totalWeight = 0;
        foreach (ConditionEntry condition in Conditions)
        {
            if (condition.Weight > 0) totalWeight += condition.Weight;
        }
        return totalWeight;
    }

}

[System.Serializable]
public struct DiseaseInfo
{
    public Disease Disease;
    public float Weight;
    public int UnlockDay;
    public StageInfo[] Stages;

    public bool IsAvailable(int day)
    {
        if (UnlockDay > day || Weight <= 0 || Stages == null) return false;
        foreach (StageInfo stage in Stages)
            if (stage.Weight > 0) return true;
        return false;
    }
}

[System.Serializable]
public struct SymptomInfo
{
    public Symptom Symptom;
    public BodyZone[] Zones;
    public DetectionMethod Detection;
}

[System.Serializable]
public struct StageInfo
{
    public DiseaseStage Stage;
    public float Weight;
    //public Symptom KeySymptom; временно убрано. Когда три всего четыре болезни плохо будет работать
    public Symptom[] OtherSymptoms;
    public UrineColor UrineColor;
}

[System.Serializable]
public struct ConditionEntry
{
    public Condition Condition;
    public float Weight;
    public Symptom[] Symptoms;
    public UrineColor UrineColor;
}
