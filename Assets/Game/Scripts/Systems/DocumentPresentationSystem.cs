using UnityEngine;
using Leopotam.Ecs;
using System.Collections.Generic;

public class DocumentPresentationSystem: Injects, IEcsInitSystem, IEcsRunSystem
{
    private EcsFilter<ArrivedEvent> _travelerArrivedEventFilter;
    private EcsFilter<AwayTravelerEvent> _awayTravelerEventFilter;
    private DocumentsScreen _documentsScreen;

    public void Init()
    {
        _documentsScreen = UI.DocumentsScreen;
        _documentsScreen.TravelPassView.gameObject.SetActive(false);
        _documentsScreen.BirthRecordView.gameObject.SetActive(false);
        _documentsScreen.HealthCertificateView.gameObject.SetActive(false);
    }

    public void Run()
    {
        foreach (int i in _travelerArrivedEventFilter)
        {
            var travelerEntity = _travelerArrivedEventFilter.Get1(i).Character;
            if (!travelerEntity.IsAlive()) continue;
            if (!travelerEntity.Has<AtDeskFlag>()) continue;

            if (travelerEntity.Has<TravelerPassComponent>())
            {
                ref var document = ref travelerEntity.Get<TravelerPassComponent>();
                FillFields(_documentsScreen.TravelPassView, document.DocFields, document.Heraldry);
                _documentsScreen.TravelPassView.gameObject.SetActive(true);
            }
            if (travelerEntity.Has<BirthRecordComponent>())
            {
                ref var document = ref travelerEntity.Get<BirthRecordComponent>();
                FillFields(_documentsScreen.BirthRecordView, document.DocFields, document.Heraldry);
                _documentsScreen.BirthRecordView.gameObject.SetActive(true);
            }
            if (travelerEntity.Has<HealthCertificateComponent>())
            {
                ref var document = ref travelerEntity.Get<HealthCertificateComponent>();
                FillFields(_documentsScreen.HealthCertificateView, document.DocFields, document.Heraldry);
                _documentsScreen.HealthCertificateView.gameObject.SetActive(true);
            }
            //на будущее в каждый if //евент анимации появляения документа
        }
        foreach (int i in _awayTravelerEventFilter)
        {
            //На будущее евент анимации исчезновения документа
            _documentsScreen.TravelPassView.gameObject.SetActive(false);
            _documentsScreen.BirthRecordView.gameObject.SetActive(false);
            _documentsScreen.HealthCertificateView.gameObject.SetActive(false);
        }
    }

    private void FillFields(DocumentView document, Dictionary<DocField, string> values, DocumentHeraldry marks)
    {
        foreach (var field in document.Fields)
        {
            if (field.MarkImage != null)
            {
                FillMark(field, marks);
                continue;
            }

            if (field.GetText() == null) continue;

            field.GetText().text = values.TryGetValue(
                field.GetDocField(), out string value)
                ? value
                : string.Empty;
        }
    }

    private void FillMark(InspectionFieldView field, DocumentHeraldry marks)
    {
        bool seal = field.GetDocField() == DocField.Seal;
        var id = seal ? marks.SealId : marks.ArmsId;
        var image = field.MarkImage;
        image.enabled = id != CrestId.None;
        var config = GameConfig.HeraldryConfig;
        var entry = config != null ? config.GetEntry(id) : default;

        if (seal)
            image.sprite = marks.SealVariant == CrestVariant.Counterfeit ? entry.CounterfeitSeal : entry.OriginalSeal;
        else
            image.sprite = marks.ArmsVariant == CrestVariant.Counterfeit ? entry.CounterfeitArms : entry.OriginalArms;

        image.preserveAspect = true;
        image.color = image.sprite == null ? field.PlaceholderColor : Color.white;
        if (!seal || image.sprite == null) return;

        // Temporary tints until the seal damage filters are ready.
        switch (marks.SealCondition)
        {
            case SealCondition.OldWax:
                image.color = new Color(0.65f, 0.49f, 0.32f);
                break;
            case SealCondition.Damaged:
                image.color = new Color(0.8f, 0.8f, 0.8f, 0.55f);
                break;
        }
    }
}
