using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class DropZone : MonoBehaviour, IDropHandler
{
    [SerializeField] private DropZoneType _zoneType;
    [SerializeField] private float _cardOffset = 30f;

    public DropZoneType ZoneType => _zoneType;

    public enum DropZoneType
    {
        Foundation,
        Tableau
    }

    public void OnDrop(PointerEventData eventData)
    {
        CardView card = eventData.pointerDrag.GetComponent<CardView>();
        if (card == null) return;

        List<CardView> cardStack = card.GetCardStacks();

        if (_zoneType == DropZoneType.Foundation)
        {
            if (transform.childCount == 0 && cardStack.Count == 1)
            {
                AcceptCardStack(cardStack);
            }
            else
            {
                card.ReturnCardStack();
            }
        }
        else if (_zoneType == DropZoneType.Tableau)
        {
            AcceptCardStack(cardStack);
        }
    }

    private void AcceptCardStack(List<CardView> cardStack)
    {
        int startIndex = transform.childCount;

        for (int i = 0; i < cardStack.Count; i++)
        {
            CardView stackCard = cardStack[i];
            stackCard.transform.SetParent(transform);

            if (_zoneType == DropZoneType.Tableau)
            {
                stackCard.transform.localPosition = new Vector3(0, -(startIndex + i) * _cardOffset, 0);
            }
            else
            {
                stackCard.transform.localPosition = Vector3.zero;
            }

            stackCard._canvasGroup.blocksRaycasts = true;
        }
    }
}