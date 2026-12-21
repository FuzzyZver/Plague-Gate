using UnityEngine;

[CreateAssetMenu(fileName = "DiseasesConfig", menuName = "Configs/DiseasesConfig")]
public class DiseasesConfig : ScriptableObject
{
    [Range(0, 1)] public float SickChance;
    [Range(0, 1)] public float ConditionChance;
    public int[] SymptomsPerDay;
    public DiseaseEntry[] Diseases;
    public ConditionEntry[] Conditions;
}

[System.Serializable]
public struct SymptomEntry
{
    public Symptom Symptom;
    public BodyZone[] Zones;
}

[System.Serializable]
public struct DiseaseEntry
{
    public Disease Disease;
    public DiseaseStage Stage;
    public SymptomEntry KeySymptom;
    public SymptomEntry[] OtherSymptoms;
    public UrineColor UrineColor;
}

[System.Serializable]
public struct ConditionEntry
{
    public Condition Condition;
    public SymptomEntry[] Symptoms;
}
