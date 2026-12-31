using UnityEngine;

[CreateAssetMenu(fileName = "HeraldryConfig", menuName = "Configs/HeraldryConfig")]
public class HeraldryConfig : ScriptableObject
{
    public HeraldryEntry[] Entries;

    public HeraldryEntry GetEntry(CrestId id)
    {
        if (id != CrestId.None && Entries != null)
            foreach (var entry in Entries)
                if (entry.Id == id) return entry;

        return default;
    }
}

[System.Serializable]
public struct HeraldryEntry
{
    public CrestId Id;
    public Sprite OriginalArms;
    public Sprite CounterfeitArms;
    public Sprite OriginalSeal;
    public Sprite CounterfeitSeal;
}
