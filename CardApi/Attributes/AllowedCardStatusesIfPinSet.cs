using CardApi.Models;

namespace CardApi.Attributes;

[AttributeUsage(AttributeTargets.Field)]
public class AllowedCardStatusesIfPinSet(params CardStatus[] cardStatuses) : Attribute
{
    private CardStatus[] CardStatuses { get; } = cardStatuses;

    public bool Contains(CardStatus cardStatus) =>  CardStatuses.Contains(cardStatus);
}