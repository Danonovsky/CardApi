using CardApi.Attributes;
using CardApi.Models;
using Action = CardApi.Models.Action;

namespace CardApi.Extensions;

public static class ActionExtensions
{
    public static bool IsAllowedFor(this Action action, CardType cardType)
    {
        var member = typeof(Action).GetMember(action.ToString()).FirstOrDefault();
        if (member == null)
            return false;
        
        var attribute = member
            .GetCustomAttributes(typeof(AllowedCardTypes), false)
            .Cast<AllowedCardTypes>()
            .FirstOrDefault();
        
        return attribute?.Contains(cardType) ?? false;
    }
    
    public static bool IsAllowedFor(this Action action, CardStatus cardStatus, bool isPinSet)
    {
        var member = typeof(Action).GetMember(action.ToString()).FirstOrDefault();
        if (member == null)
            return false;
        
        var statusAttribute = member
            .GetCustomAttributes(typeof(AllowedCardStatuses), false)
            .Cast<AllowedCardStatuses>()
            .FirstOrDefault();

        var pinStatusAttribute = member
            .GetCustomAttributes(typeof(AllowedCardStatusesIfPinSet), false)
            .Cast<AllowedCardStatusesIfPinSet>()
            .FirstOrDefault();
        
        var noPinStatusAttribute = member
            .GetCustomAttributes(typeof(AllowedCardStatusesIfPinNotSet), false)
            .Cast<AllowedCardStatusesIfPinNotSet>()
            .FirstOrDefault();

        var statusFlag = statusAttribute?.Contains(cardStatus) ?? false;
        var isPinSetFlag = isPinSet && (pinStatusAttribute?.Contains(cardStatus) ?? false);
        var isPinNotSetFlag = !isPinSet && (noPinStatusAttribute?.Contains(cardStatus) ?? false);
        return (statusFlag)
               || (isPinSetFlag)
               || (isPinNotSetFlag);
    }
}