using CardApi.Models;

namespace CardApi.Attributes;

[AttributeUsage(AttributeTargets.Field)]
public class AllowedCardTypes(bool all) : Attribute
{
    private bool All { get; } = all;
    private CardType[] CardTypes { get; } = [];

    public AllowedCardTypes(params CardType[] cardTypes) : this(false)
    {
        CardTypes = cardTypes;
    }

    public bool Contains(CardType cardType) => All | CardTypes.Contains(cardType);
}