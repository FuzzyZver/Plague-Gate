using UnityEngine;
using Leopotam.Ecs;

public class DocumentDragSystem : Injects, IEcsRunSystem
{
    private EcsFilter<BeginDragDocumentEvent> _beginDragDocumentEventFilter;
    private EcsFilter<DragDocumentEvent> _dragDocumentEventFilter;
    private EcsFilter<EndDragDocumentEvent> _endDragDocumentEventFilter;

    private DocumentView _draggingDocument;
    private Vector2 _offset;

    public void Run()
    {
        // A hidden GameObject can miss OnEndDrag when the traveler leaves.
        if (_draggingDocument != null && !_draggingDocument.isActiveAndEnabled)
            _draggingDocument = null;

        foreach (int i in _beginDragDocumentEventFilter)
        {
            ref var begin = ref _beginDragDocumentEventFilter.Get1(i);
            if (_draggingDocument != null || begin.DocumentView == null || !begin.DocumentView.isActiveAndEnabled)
                continue;

            var rect = begin.DocumentView.RectTransform;
            if (!TryGetLocalPoint(rect, begin.MousePosition, out var point)) continue;
            _draggingDocument = begin.DocumentView;
            _offset = rect.anchoredPosition - point;
            rect.SetAsLastSibling();
        }

        foreach (int i in _dragDocumentEventFilter)
        {
            ref var drag = ref _dragDocumentEventFilter.Get1(i);
            if (_draggingDocument == null || _draggingDocument != drag.DocumentView) continue;

            if (TryGetLocalPoint(_draggingDocument.RectTransform, drag.MousePosition, out var point))
                _draggingDocument.SetPosition(_offset + point);
        }

        foreach (int i in _endDragDocumentEventFilter)
        {
            if (_draggingDocument == _endDragDocumentEventFilter.Get1(i).DocumentView)
                _draggingDocument = null;
        }
    }

    private bool TryGetLocalPoint(RectTransform rect, Vector2 position, out Vector2 point)
    {
        // Documents use centered anchors on a Screen Space - Overlay canvas.
        return RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)rect.parent, position, null, out point);
    }
}
