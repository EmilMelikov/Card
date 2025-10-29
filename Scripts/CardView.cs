using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class CardView : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    public CanvasGroup _canvasGroup;
    private Transform _originalParent;
    private Vector3 _originalLocalPosition;
    private List<CardView> _cardStack = new List<CardView>();
    private bool _isDraggingStack = false;
    private Vector3 _dragOffset;
    private List<Transform> _originalParents = new List<Transform>();
    private List<Vector3> _originalPositions = new List<Vector3>();

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _originalParent = transform.parent;
        _originalLocalPosition = transform.localPosition;

        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            transform as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector3 worldPoint);
        _dragOffset = transform.position - worldPoint;

        DropZone parentZone = _originalParent?.GetComponent<DropZone>();
        if (parentZone != null && parentZone.ZoneType == DropZone.DropZoneType.Tableau)
        {
            _cardStack = GetCardStack();
            _isDraggingStack = _cardStack.Count > 1;

            _originalParents.Clear();
            _originalPositions.Clear();

            foreach (CardView card in _cardStack)
            {
                _originalParents.Add(card.transform.parent);
                _originalPositions.Add(card.transform.localPosition);
                card._canvasGroup.blocksRaycasts = false;
            }

            foreach (CardView card in _cardStack)
            {
                card.transform.SetParent(transform.root);
            }
            transform.SetAsLastSibling();
        }
        else
        {
            _isDraggingStack = false;
            _cardStack.Clear();
            _cardStack.Add(this);
            _originalParents.Add(_originalParent);
            _originalPositions.Add(_originalLocalPosition);
            transform.SetParent(transform.root);
            transform.SetAsLastSibling();
            _canvasGroup.blocksRaycasts = false;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            transform as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector3 worldPoint);

        Vector3 targetPosition = worldPoint + _dragOffset;
        transform.position = targetPosition;

        if (_isDraggingStack && _cardStack.Count > 1)
        {
            for (int i = 1; i < _cardStack.Count; i++)
            {
                CardView card = _cardStack[i];
                card.transform.position = targetPosition + new Vector3(0, -i * 20f, 0);
            }
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (transform.parent == transform.root)
        {
            ReturnCardStack();
        }

        _isDraggingStack = false;
        _cardStack.Clear();
        _originalParents.Clear();
        _originalPositions.Clear();
    }

    public List<CardView> GetCardStacks()
    {
        return _cardStack;
    }

    public void ReturnCardStack()
    {
        for (int i = 0; i < _cardStack.Count; i++)
        {
            CardView card = _cardStack[i];
            card.transform.SetParent(_originalParents[i]);
            card.transform.localPosition = _originalPositions[i];
            card._canvasGroup.blocksRaycasts = true;
        }
    }

    private List<CardView> GetCardStack()
    {
        List<CardView> stack = new List<CardView>();

        int currentIndex = transform.GetSiblingIndex();
        Transform parent = transform.parent;

        for (int i = currentIndex; i < parent.childCount; i++)
        {
            CardView card = parent.GetChild(i).GetComponent<CardView>();
            if (card != null)
            {
                stack.Add(card);
            }
        }

        return stack;
    }
}