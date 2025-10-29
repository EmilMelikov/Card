using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [SerializeField] private CardView _cardPrefab;
    [SerializeField] private Transform _deckParent;
    [SerializeField] private Transform[] _tableauParents;
    [SerializeField] private Transform[] _foundationParents;

    private Stack<CardView> _cardStack = new Stack<CardView>();
    private const int TOTAL_CARDS = 52;

    private void Start()
    {
        CreateDeck();
        ShuffleDeck();
    }

    private void CreateDeck()
    {
        for (int i = 0; i < TOTAL_CARDS; i++)
        {
            CardView cardView = Instantiate(_cardPrefab, _deckParent);
            cardView.transform.localPosition = Vector3.zero;
            _cardStack.Push(cardView);
        }
    }

    private void ShuffleDeck()
    {
        List<CardView> cardList = new List<CardView>(_cardStack);

        for (int i = 0; i < cardList.Count; i++)
        {
            CardView temp = cardList[i];
            int randomIndex = Random.Range(i, cardList.Count);
            cardList[i] = cardList[randomIndex];
            cardList[randomIndex] = temp;
        }

        _cardStack.Clear();
        foreach (CardView card in cardList)
        {
            _cardStack.Push(card);
        }
    }
}