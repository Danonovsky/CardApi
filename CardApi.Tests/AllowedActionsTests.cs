using CardApi.Models;
using CardApi.Services;
using Action = CardApi.Models.Action;

namespace CardApi.Tests;

public class AllowedActionsTests
{
    private readonly CardService  _cardService = new();
    private static readonly CardType[] AllCardTypes = [
        CardType.Prepaid, 
        CardType.Debit, 
        CardType.Credit
    ]; 
    private static readonly CardStatus[] AllCardStatuses = [
        CardStatus.Ordered, 
        CardStatus.Inactive, 
        CardStatus.Active, 
        CardStatus.Restricted, 
        CardStatus.Blocked, 
        CardStatus.Expired, 
        CardStatus.Closed
    ];
    
    public static IEnumerable<object[]> ActionRules => new List<object[]>
    {
        new object[] { Action.Action1, AllCardTypes, new[] { CardStatus.Active }, new[] { CardStatus.Active } },
        new object[] { Action.Action2, AllCardTypes, new[] { CardStatus.Inactive}, new[] { CardStatus.Inactive} },
        new object[] { Action.Action3, AllCardTypes, AllCardStatuses, AllCardStatuses },
        new object[] { Action.Action4, AllCardTypes, AllCardStatuses, AllCardStatuses },
        new object[] { Action.Action5, new[] { CardType.Credit }, AllCardStatuses, AllCardStatuses },
        new object[] { Action.Action6, AllCardTypes, new[] { CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active, CardStatus.Blocked }, new CardStatus[] {} },
        new object[] { Action.Action7, AllCardTypes, new[] { CardStatus.Blocked }, new[] { CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active } },
        new object[] { Action.Action8, AllCardTypes, new[] { CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active, CardStatus.Blocked}, new[] { CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active, CardStatus.Blocked} },
        new object[] { Action.Action9, AllCardTypes, AllCardStatuses, AllCardStatuses },
        new object[] { Action.Action10, AllCardTypes, new[] { CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active }, new[] { CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active } },
        new object[] { Action.Action11, AllCardTypes, new[] { CardStatus.Inactive, CardStatus.Active }, new[] { CardStatus.Inactive, CardStatus.Active } },
        new object[] { Action.Action12, AllCardTypes, new[] { CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active }, new[] { CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active } },
        new object[] { Action.Action13, AllCardTypes, new[] { CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active }, new[] { CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active } },
    };
    
    [Theory]
    [MemberData(nameof(ActionRules))]
    public void Action_ShouldBeAvailableOnlyFor2(
        Action action,
        CardType[] allowedCardTypes,
        CardStatus[] allowedCardStatusesIfPinSet,
        CardStatus[] allowedCardStatusesIfPinNotSet)
    {
        foreach (var cardType in Enum.GetValues<CardType>())
        {
            foreach (var cardStatus in Enum.GetValues<CardStatus>())
            {
                foreach (var hasPin in new[] { true, false })
                {
                    var cardDetails = new CardDetails("1234", cardType, cardStatus, hasPin);
                    var receivedActions = _cardService.GetAllowedActions(cardDetails);
                    if (allowedCardTypes.Contains(cardType)
                        && ((allowedCardStatusesIfPinSet.Contains(cardStatus) && hasPin)
                        || (allowedCardStatusesIfPinNotSet.Contains(cardStatus) && !hasPin)))
                    {
                        Assert.Contains(action, receivedActions);
                    }
                    else
                    {
                        Assert.DoesNotContain(action, receivedActions);
                    }
                }
            }
        }
    }
}