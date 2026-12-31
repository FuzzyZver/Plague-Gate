using UnityEngine;
using Leopotam.Ecs;
using System.Collections.Generic;

public class TravelerGenerationSystem : Injects, IEcsInitSystem, IEcsRunSystem
{
    private EcsFilter<TravelerGenerateEvent> _travelerGenerateEventFilter;
    private TravelersConfig _travelersConfig;
    private DocumentsConfig _documentsConfig;
    private readonly List<DocField> _fieldBuffer = new List<DocField>();
    private int _validYears;
    private int _seed;

    public void Init()
    {
        _travelersConfig = GameConfig.TravelersConfig;
        _documentsConfig = GameConfig.DocumentsConfig;
        _seed = GameConfig.CommonConfig.Seed;
    }

    public void Run()
    {
        foreach(var i in _travelerGenerateEventFilter)
        {
            var rng = new System.Random(_seed);
            int travelerCount = GameConfig.TravelersConfig.TravelersPerDay;
            for(int j = 0; j < travelerCount; j++)
            {
                TravelerActor traveler = Object.Instantiate(GameConfig.TravelersConfig.TravelerPrefab, SceneData.TravelersSpawnPoint);
                traveler.Init(EcsWorld);
                var travelerEntity = traveler.GetEntity();

                GenerateTraveler(travelerEntity, rng);
                travelerEntity.Get<MoveSpeedComponent>().Value = GameConfig.TravelersConfig.WalkSpeed;
                travelerEntity.Get<QueuedFlag>().QueueIndex = j;
#if DEV_OVERLAY
                LogTraveler(travelerEntity, j);
#endif
            }
            Debug.Log($"Generated {travelerCount} travelers.");
        }
    }

    private void GenerateTraveler(EcsEntity travelerEntity, System.Random rng)
    {

        //The correct traveler data base
        Dictionary<DocField, string> docInfo = new Dictionary<DocField, string>();

        Gender gender = (Gender)rng.Next(0, 2);
        string genderString = gender == Gender.Male ? _documentsConfig.MaleLabel : _documentsConfig.FemaleLabel;
        docInfo.Add(DocField.Gender, genderString);

        string firstName = gender == Gender.Male ? _travelersConfig.MaleNames[rng.Next(_travelersConfig.MaleNames.Length)] 
            : _travelersConfig.FemaleNames[rng.Next(_travelersConfig.FemaleNames.Length)];
        docInfo.Add(DocField.FirstName, firstName);
        string lastName = gender == Gender.Male ? _travelersConfig.MaleEpithets[rng.Next(_travelersConfig.MaleEpithets.Length)]
            : _travelersConfig.FemaleEpithets[rng.Next(_travelersConfig.FemaleEpithets.Length)];
        docInfo.Add(DocField.LastName, lastName);

        OccupationEntry occupationEntry = _travelersConfig.OccupationEntry[rng.Next(_travelersConfig.OccupationEntry.Length)];
        string occupationString = gender == Gender.Male ? occupationEntry.MaleTitle : occupationEntry.FemaleTitle;
        Occupation occupation = occupationEntry.Occupation;
        docInfo.Add(DocField.Occupation, occupationString);

        bool haveSecret = rng.NextDouble() < _travelersConfig.SecretChance;
        Secret travelerSecret = haveSecret == true ? (Secret)rng.Next(1, System.Enum.GetValues(typeof(Secret)).Length) : Secret.None;

        bool haveBodyMark = rng.NextDouble() < _travelersConfig.BodyMarkChance;
        BodyMark travelerBodyMark = haveBodyMark == true ? (BodyMark)rng.Next(1, System.Enum.GetValues(typeof(BodyMark)).Length) : BodyMark.None;

        DistrictEntry districtEntry = _travelersConfig.Districts[rng.Next(_travelersConfig.Districts.Length)];
        string district = districtEntry.District;
        string settlement = districtEntry.Settlements[rng.Next(0, districtEntry.Settlements.Length)];
        docInfo.Add(DocField.District, district);
        docInfo.Add(DocField.Settlement, settlement);

        int age = rng.Next(_travelersConfig.MinAge, _travelersConfig.MaxAge);
        string birthYear = (_documentsConfig.CurrentYear - age).ToString();
        docInfo.Add(DocField.BirthYear, birthYear);


        travelerEntity.Get<TravelerComponent>() = new TravelerComponent
        {
            FirstName = firstName,
            LastName = lastName,
            Gender = gender,
            OccupationTitle = occupationString,
            Occupation = occupation,
            Secret = travelerSecret,
            BodyMark = travelerBodyMark
        };

        //Documents fields
        foreach (DocumentChance entry in _documentsConfig.DocumentChance)
        {
            if (rng.NextDouble() >= entry.HaveChance) continue;

            ForgeryType forgeryType = ForgeryType.None;
            DocField forgedField = default;
            var heraldry = new DocumentHeraldry
            {
                ArmsId = System.Array.IndexOf(entry.Fields, DocField.CoatOfArms) >= 0 ? districtEntry.CrestId : CrestId.None,
                SealId = System.Array.IndexOf(entry.Fields, DocField.Seal) >= 0 ? districtEntry.CrestId : CrestId.None
            };
            if (rng.NextDouble() < entry.ForgeryChance)
                forgeryType = PickForgery(entry.Fields, rng, ref heraldry, out forgedField);

            switch (entry.Type)
            {
                case DocumentType.TravelPass:
                    ref var travelPass = ref travelerEntity.Get<TravelerPassComponent>();
                    SetDocData(entry, docInfo, travelPass.DocFields, forgeryType, forgedField, gender, rng);
                    travelPass.ForgeryType = forgeryType;
                    travelPass.ForgedField = forgedField;
                    travelPass.Heraldry = heraldry;
                    break;
                case DocumentType.BirthRecord:
                    ref var birthRecord = ref travelerEntity.Get<BirthRecordComponent>();
                    SetDocData(entry, docInfo, birthRecord.DocFields, forgeryType, forgedField, gender, rng);
                    birthRecord.ForgeryType = forgeryType;
                    birthRecord.ForgedField = forgedField;
                    birthRecord.Heraldry = heraldry;
                    break;
                case DocumentType.HealthCertificate:
                    ref var healthCertificate = ref travelerEntity.Get<HealthCertificateComponent>();
                    SetDocData(entry, docInfo, healthCertificate.DocFields, forgeryType, forgedField, gender, rng);
                    healthCertificate.ForgeryType = forgeryType;
                    healthCertificate.ForgedField = forgedField;
                    healthCertificate.Heraldry = heraldry;
                    break;
            }
        }

        docInfo.Clear();
    }

    private void SetDocData(DocumentChance entry, Dictionary<DocField, string> docInfo, Dictionary<DocField, string> target,
                            ForgeryType forgeryType, DocField forgedField, Gender gender, System.Random rng)
    {
        foreach (DocField docField in entry.Fields)
        {
            if (docField == DocField.CoatOfArms || docField == DocField.Seal) continue;
            if (docInfo.TryGetValue(docField, out string value))
                target[docField] = value;
            else
                target[docField] = GetDocValue(entry.Type, docField, docInfo, target, rng);
        }

        if (forgeryType == ForgeryType.OldSealOnNewParchment)
        {
            // Keep the original validity period when the parchment is newly issued.
            target[DocField.IssueDate] = _documentsConfig.CurrentYear.ToString();
            if (target.ContainsKey(DocField.ValidUntil))
                target[DocField.ValidUntil] = (_documentsConfig.CurrentYear + _validYears).ToString();
        }

        if (forgeryType != ForgeryType.None && forgedField != DocField.CoatOfArms && forgedField != DocField.Seal)
            target[forgedField] = GetFakeValue(forgedField, target[forgedField], gender, rng);
    }

    private string GetDocValue(DocumentType docType, DocField docField, Dictionary<DocField, string> docInfo,
                               Dictionary<DocField, string> target, System.Random rng)
    {
        switch (docField)
        {
            case DocField.Purpose:
                return _documentsConfig.Purposes[rng.Next(_documentsConfig.Purposes.Length)];

            case DocField.IssuedBy:
                string[] issuers = docType switch
                {
                    DocumentType.TravelPass => _documentsConfig.TravelPassIssuers,
                    DocumentType.BirthRecord => _documentsConfig.BirthRecordIssuers,
                    _ => _documentsConfig.HealthCertificateIssuers
                };
                return string.Format(issuers[rng.Next(issuers.Length)], docInfo[DocField.Settlement]);

            case DocField.Parish:
                return string.Format(_documentsConfig.ParishFormat, docInfo[DocField.Settlement]);

            case DocField.IssueDate:
                _validYears = docType == DocumentType.TravelPass
                    ? rng.Next(_documentsConfig.TravelPassValidYearsMin, _documentsConfig.TravelPassValidYearsMax + 1)
                    : _documentsConfig.HealthCertificateValidYears;
                return (_documentsConfig.CurrentYear - rng.Next(0, _validYears)).ToString();

            case DocField.ValidUntil:
                int issueYear = target.TryGetValue(DocField.IssueDate, out string issueDate)
                    ? int.Parse(issueDate)
                    : _documentsConfig.CurrentYear;
                return (issueYear + _validYears).ToString();

            default:
                return string.Empty;
        }
    }

    private ForgeryType PickForgery(DocField[] docFields, System.Random rng, ref DocumentHeraldry heraldry, out DocField forgedField)
    {
        forgedField = default;
        ForgeryType[] allowed = _documentsConfig.AllowedForgeries;
        if (allowed == null || allowed.Length == 0) return ForgeryType.None;

        int start = rng.Next(allowed.Length);
        for (int k = 0; k < allowed.Length; k++)
        {
            ForgeryType forgeryType = allowed[(start + k) % allowed.Length];
            if (!TryGetForgedField(forgeryType, docFields, rng, out var field)) continue;
            if ((field == DocField.CoatOfArms || field == DocField.Seal) &&
                !TryForgeMark(forgeryType, rng, ref heraldry)) continue;

            forgedField = field;
            return forgeryType;
        }
        return ForgeryType.None;
    }

    private bool TryGetForgedField(ForgeryType forgeryType, DocField[] docFields, System.Random rng, out DocField forgedField)
    {
        _fieldBuffer.Clear();
        switch (forgeryType)
        {
            case ForgeryType.NameMismatch:
                AddIfPresent(DocField.FirstName, docFields);
                AddIfPresent(DocField.LastName, docFields);
                break;
            case ForgeryType.ErasedText:
                AddIfPresent(DocField.FirstName, docFields);
                AddIfPresent(DocField.LastName, docFields);
                AddIfPresent(DocField.Settlement, docFields);
                AddIfPresent(DocField.BirthYear, docFields);
                break;
            case ForgeryType.WrongDistrict:
                AddIfPresent(DocField.District, docFields);
                break;
            case ForgeryType.Expired:
                AddIfPresent(DocField.ValidUntil, docFields);
                break;
            case ForgeryType.ForeignArms:
            case ForgeryType.CounterfeitArms:
                AddIfPresent(DocField.CoatOfArms, docFields);
                break;
            case ForgeryType.OldSealOnNewParchment:
                if (System.Array.IndexOf(docFields, DocField.IssueDate) >= 0)
                    AddIfPresent(DocField.Seal, docFields);
                break;
            case ForgeryType.ForeignSeal:
            case ForgeryType.CounterfeitSeal:
            case ForgeryType.DamagedSeal:
                AddIfPresent(DocField.Seal, docFields);
                break;
        }

        if (_fieldBuffer.Count == 0)
        {
            forgedField = default;
            return false;
        }

        forgedField = _fieldBuffer[rng.Next(_fieldBuffer.Count)];
        return true;
    }

    // A missing or identical sprite must not create an invisible discrepancy.
    private bool TryForgeMark(ForgeryType type, System.Random rng, ref DocumentHeraldry marks)
    {
        var config = GameConfig.HeraldryConfig;
        if (config == null) return false;

        bool seal = type != ForgeryType.ForeignArms && type != ForgeryType.CounterfeitArms;
        var id = seal ? marks.SealId : marks.ArmsId;
        var entry = config.GetEntry(id);
        var original = seal ? entry.OriginalSeal : entry.OriginalArms;
        if (original == null) return false;

        switch (type)
        {
            case ForgeryType.ForeignArms:
            case ForgeryType.ForeignSeal:
                var other = GetForeignCrest(id, original, seal, rng);
                if (other == CrestId.None) return false;
                if (seal) marks.SealId = other;
                else marks.ArmsId = other;
                return true;
            case ForgeryType.CounterfeitArms:
                if (entry.CounterfeitArms == null || entry.CounterfeitArms == original) return false;
                marks.ArmsVariant = CrestVariant.Counterfeit;
                return true;
            case ForgeryType.CounterfeitSeal:
                if (entry.CounterfeitSeal == null || entry.CounterfeitSeal == original) return false;
                marks.SealVariant = CrestVariant.Counterfeit;
                return true;
            case ForgeryType.OldSealOnNewParchment:
                marks.SealCondition = SealCondition.OldWax;
                return true;
            case ForgeryType.DamagedSeal:
                marks.SealCondition = SealCondition.Damaged;
                return true;
            default:
                return false;
        }
    }

    private CrestId GetForeignCrest(CrestId original, Sprite image, bool seal, System.Random rng)
    {
        var districts = _travelersConfig.Districts;
        int start = rng.Next(districts.Length);
        for (int i = 0; i < districts.Length; i++)
        {
            var id = districts[(start + i) % districts.Length].CrestId;
            if (id == original || id == CrestId.None) continue;

            var entry = GameConfig.HeraldryConfig.GetEntry(id);
            var candidate = seal ? entry.OriginalSeal : entry.OriginalArms;
            if (candidate != null && candidate != image) return id;
        }
        return CrestId.None;
    }

    private void AddIfPresent(DocField docField, DocField[] docFields)
    {
        if (System.Array.IndexOf(docFields, docField) >= 0)
            _fieldBuffer.Add(docField);
    }

    private string GetFakeValue(DocField docField, string trueValue, Gender gender, System.Random rng)
    {
        switch (docField)
        {
            case DocField.FirstName:
                return PickOther(gender == Gender.Male ? _travelersConfig.MaleNames : _travelersConfig.FemaleNames, trueValue, rng);

            case DocField.LastName:
                return PickOther(gender == Gender.Male ? _travelersConfig.MaleEpithets : _travelersConfig.FemaleEpithets, trueValue, rng);

            case DocField.Settlement:
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    DistrictEntry districtEntry = _travelersConfig.Districts[rng.Next(_travelersConfig.Districts.Length)];
                    string candidate = districtEntry.Settlements[rng.Next(districtEntry.Settlements.Length)];
                    if (candidate != trueValue) return candidate;
                }
                return trueValue;

            case DocField.District:
                DistrictEntry[] districts = _travelersConfig.Districts;
                if (districts.Length < 2) return trueValue;
                int index = rng.Next(districts.Length);
                if (districts[index].District == trueValue)
                    index = (index + 1 + rng.Next(districts.Length - 1)) % districts.Length;
                return districts[index].District;

            case DocField.BirthYear:
                int shift = rng.Next(1, 6) * (rng.Next(0, 2) == 0 ? -1 : 1);
                return (int.Parse(trueValue) + shift).ToString();

            case DocField.ValidUntil:
                return (_documentsConfig.CurrentYear - rng.Next(1, 4)).ToString();

            default:
                return trueValue;
        }
    }

    private string PickOther(string[] pool, string trueValue, System.Random rng)
    {
        if (pool.Length < 2) return trueValue;
        int index = rng.Next(pool.Length);
        if (pool[index] == trueValue)
            index = (index + 1 + rng.Next(pool.Length - 1)) % pool.Length;
        return pool[index];
    }

#if DEV_OVERLAY
    private void LogTraveler(EcsEntity travelerEntity, int queueIndex)
    {
        var builder = new System.Text.StringBuilder();
        ref var traveler = ref travelerEntity.Get<TravelerComponent>();
        builder.AppendLine($"[TRAVELER {queueIndex}] {traveler.FirstName} {traveler.LastName} | {traveler.Gender} | " +
                           $"{traveler.Occupation} ({traveler.OccupationTitle}) | Secret: {traveler.Secret} | Mark: {traveler.BodyMark}");

        if (travelerEntity.Has<HealthComponent>())
        {
            ref var health = ref travelerEntity.Get<HealthComponent>();
            builder.AppendLine($"  Health: {health.Disease} {health.DiseaseStage} | Condition: {health.Condition}");
        }

        if (travelerEntity.Has<TravelerPassComponent>())
        {
            ref var doc = ref travelerEntity.Get<TravelerPassComponent>();
            AppendDocument(builder, "TravelPass", doc.DocFields, doc.ForgeryType, doc.ForgedField, doc.Heraldry);
        }
        else builder.AppendLine("  TravelPass: MISSING");

        if (travelerEntity.Has<BirthRecordComponent>())
        {
            ref var doc = ref travelerEntity.Get<BirthRecordComponent>();
            AppendDocument(builder, "BirthRecord", doc.DocFields, doc.ForgeryType, doc.ForgedField, doc.Heraldry);
        }
        else builder.AppendLine("  BirthRecord: MISSING");

        if (travelerEntity.Has<HealthCertificateComponent>())
        {
            ref var doc = ref travelerEntity.Get<HealthCertificateComponent>();
            AppendDocument(builder, "HealthCertificate", doc.DocFields, doc.ForgeryType, doc.ForgedField, doc.Heraldry);
        }
        else builder.AppendLine("  HealthCertificate: MISSING");

        Debug.Log(builder.ToString());
    }

    private void AppendDocument(System.Text.StringBuilder builder, string title, Dictionary<DocField, string> fields,
                                ForgeryType forgeryType, DocField forgedField, DocumentHeraldry marks)
    {
        builder.AppendLine(forgeryType == ForgeryType.None
            ? $"  {title}: genuine"
            : $"  {title}: FORGED {forgeryType} -> {forgedField}");

        if (marks.ArmsId != CrestId.None)
            builder.AppendLine($"    Arms: {marks.ArmsId} / {marks.ArmsVariant}");
        if (marks.SealId != CrestId.None)
            builder.AppendLine($"    Seal: {marks.SealId} / {marks.SealVariant} / {marks.SealCondition}");

        foreach (var pair in fields)
            builder.AppendLine($"    {pair.Key}: {pair.Value}");
    }
#endif
}
