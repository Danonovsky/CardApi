namespace CardApi.Models;

public enum CardType
{
    Prepaid,
    Debit,
    Credit
}

public static class CardTypeHelper
{
    public static CardType[] All => [CardType.Prepaid, CardType.Debit, CardType.Credit];
}