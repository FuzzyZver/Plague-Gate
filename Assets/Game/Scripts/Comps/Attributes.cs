using UnityEngine;
using System.Collections.Generic;
using Leopotam.Ecs;

// ═══ ATTRIBUTE ═══ свойства сущности

public struct TravelerComponent
{
    public string FirstName;
    public string LastName;
    public Gender Gender;

    public string OccupationTitle;
    public Occupation Occupation;

    public Secret Secret;

    //Special trait, like a scar or a brand, that can be used to identify the traveler
    public BodyMark BodyMark;
}

public struct HealthComponent
{
    public Disease Disease;
    public DiseaseStage DiseaseStage;
    public Condition Condition;
    public Dictionary<Symptom, BodyZone> Symptoms;
    //В зависимоста от сложности надо будет в new...(count)задачать количество сиптомов. Так например в начале их может быть много, а к концу меньше.
    public UrineColor UrineColor;
}

public struct TravelerPassComponent : IEcsAutoReset<TravelerPassComponent>
{
    public Dictionary<DocField, string> DocFields;
    public ForgeryType ForgeryType;
    public DocField ForgedField;
    
    public void AutoReset(ref TravelerPassComponent comp)
    {
        var docFields = comp.DocFields ?? new Dictionary<DocField, string>();
        docFields.Clear();
        comp = default;
        comp.DocFields = docFields;
    }
}

public struct BirthRecordComponent : IEcsAutoReset<BirthRecordComponent>
{
    public Dictionary<DocField, string> DocFields;
    public ForgeryType ForgeryType;
    public DocField ForgedField;

    public void AutoReset(ref BirthRecordComponent comp)
    {
        var docFields = comp.DocFields ?? new Dictionary<DocField, string>();
        docFields.Clear();
        comp = default;
        comp.DocFields = docFields;
    }
}

public struct HealthCertificateComponent : IEcsAutoReset<HealthCertificateComponent>
{
    public Dictionary<DocField, string> DocFields;
    public ForgeryType ForgeryType;
    public DocField ForgedField;

    public void AutoReset(ref HealthCertificateComponent comp)
    {
        var docFields = comp.DocFields ?? new Dictionary<DocField, string>();
        docFields.Clear();
        comp = default;
        comp.DocFields = docFields;
    }
}

public struct MoveSpeedComponent { public float Value; }
public struct MoveTargetComponent { public Vector2 Point; }
