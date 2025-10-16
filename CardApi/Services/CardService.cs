using CardApi.Extensions;
using CardApi.Models;
using Action = CardApi.Models.Action;

namespace CardApi.Services;

public class CardService
{
    private readonly Dictionary<string, Dictionary<string, CardDetails>> _userCards = CreateSampleUserCards();

    public async Task<CardDetails?> GetCardDetails(string userId, string cardNumber)
    {
        await Task.Delay(1000);
        
        if(_userCards.TryGetValue(userId, out var cards)
           && cards.TryGetValue(cardNumber, out var cardDetails))
        {
            return cardDetails;
        }

        return null;
    }

    public List<Action> GetAllowedActions(CardDetails cardDetails)
    {
        var allActions = (Action[])Enum.GetValues(typeof(Action));
        return allActions
            .Where(action => 
                action.IsAllowedFor(cardDetails.CardType) 
                && action.IsAllowedFor(cardDetails.CardStatus, cardDetails.IsPinSet))
            .ToList();
    }
    

    public Dictionary<string, Dictionary<string, CardDetails>> GetAllCards()
    {
        return _userCards;
    }

    private static Dictionary<string, Dictionary<string, CardDetails>> CreateSampleUserCards()
    {
        var userCards = new Dictionary<string, Dictionary<string, CardDetails>>();
        for (var i = 1; i <= 3; i++)
        {
            var cards = new Dictionary<string, CardDetails>();
            var cardIndex = 1;
            foreach (CardType cardType in Enum.GetValues(typeof(CardType)))
            {
                foreach (CardStatus cardStatus in Enum.GetValues(typeof(CardStatus)))
                {
                    var cardNumber = $"Card{i}{cardIndex}";
                    cards.Add(cardNumber,
                        new CardDetails(
                            CardNumber: cardNumber,
                            CardType: cardType,
                            CardStatus: cardStatus,
                            IsPinSet:cardIndex % 2 == 0));
                    cardIndex++;
                }
            }

            var userId = $"User{i}";
            userCards.Add(userId, cards);
        }
        return userCards;
    }
}