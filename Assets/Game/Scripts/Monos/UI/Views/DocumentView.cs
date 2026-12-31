using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;
using UnityEngine.EventSystems;
using Leopotam.Ecs;

public class DocumentView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [FormerlySerializedAs("Type"), SerializeField] private DocumentType _type;
    private EcsWorld _world;

    [FormerlySerializedAs("RectTransform"), SerializeField] private RectTransform _rectTransform;
    [FormerlySerializedAs("Fields"), SerializeField] private InspectionFieldView[] _fields;
    [FormerlySerializedAs("Background"), SerializeField] private Image _background;

    public InspectionFieldView[] Fields => _fields;
    public RectTransform RectTransform => _rectTransform;

    public void Init(EcsWorld world)
    {
        _world = world;
    }

    public void SetPosition(Vector2 vector2)
    {
        _rectTransform.anchoredPosition = vector2;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        _world.NewEntity().Get<BeginDragDocumentEvent>() = new BeginDragDocumentEvent()
        {
            DocumentView = this,
            MousePosition = eventData.pressPosition
        };
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        _world.NewEntity().Get<DragDocumentEvent>() = new DragDocumentEvent()
        {
            DocumentView = this,
            MousePosition = eventData.position
        };
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        _world.NewEntity().Get<EndDragDocumentEvent>().DocumentView = this;
    }
}
