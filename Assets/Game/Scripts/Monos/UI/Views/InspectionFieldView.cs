using UnityEngine;
using Leopotam.Ecs;
using UnityEngine.UI;
using UnityEngine.Serialization;
using UnityEngine.EventSystems;
using TMPro;

public class InspectionFieldView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private DocumentType _documentType;
    [SerializeField] private DocField _docField;

    [FormerlySerializedAs("NeedlePoint"), SerializeField] private RectTransform _needlePoint;
    [FormerlySerializedAs("HighLight"), SerializeField] private Image _highLight;
    [SerializeField] private TextMeshProUGUI _text;

    private EcsWorld _world;
    public Image MarkImage { get; private set; }
    public Color PlaceholderColor { get; private set; }

    public void Init(EcsWorld world)
    {
        _world = world;
        if (_docField == DocField.CoatOfArms || _docField == DocField.Seal)
        {
            MarkImage = GetComponent<Image>();
            if (MarkImage != null) PlaceholderColor = MarkImage.color;
        }
        else if (_text == null)
            _text = GetComponentInChildren<TextMeshProUGUI>(true);
    }

    public DocumentType GetDocumentType() => _documentType;
    public DocField GetDocField() => _docField;
    public TextMeshProUGUI GetText() => _text;

    public void OnPointerClick(PointerEventData eventData)
    {
        _world.NewEntity().Get<InspectionClickEvent>().InspectionField = this;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _world.NewEntity().Get<InspectionEnterEvent>().InspectionField = this;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _world.NewEntity().Get<InspectionExitEvent>().InspectionField = this;
    }
}
