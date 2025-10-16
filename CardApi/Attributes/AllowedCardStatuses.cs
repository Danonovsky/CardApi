using CardApi.Models;

namespace CardApi.Attributes;

[AttributeUsage(AttributeTargets.Field)]
public class AllowedCardStatuses(bool all) : Attribute
{
    private bool All { get; } = all;
    private CardStatus[] CardStatuses { get; } = [];

    public AllowedCardStatuses(params CardStatus[] cardStatuses) : this(false)
    {
        CardStatuses = cardStatuses;
    }

    public bool Contains(CardStatus cardStatus) => All | CardStatuses.Contains(cardStatus);
}