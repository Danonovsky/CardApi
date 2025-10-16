using CardApi.Attributes;

namespace CardApi.Models;

public enum Action
{
    [AllowedCardTypes(true), AllowedCardStatuses(CardStatus.Active)]
    Action1,
    [AllowedCardTypes(true), AllowedCardStatuses(CardStatus.Inactive)]
    Action2,
    [AllowedCardTypes(true), AllowedCardStatuses(true)]
    Action3,
    [AllowedCardTypes(true), AllowedCardStatuses(true)]
    Action4,
    [AllowedCardTypes(CardType.Credit), AllowedCardStatuses(true)]
    Action5,
    [AllowedCardTypes(true),
     AllowedCardStatusesIfPinSet(CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active, CardStatus.Blocked)]
    Action6,
    [AllowedCardTypes(true),
    AllowedCardStatusesIfPinNotSet(CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active),
    AllowedCardStatusesIfPinSet(CardStatus.Blocked)]
    Action7,
    [AllowedCardTypes(true),
    AllowedCardStatuses(CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active, CardStatus.Blocked)]
    Action8,
    [AllowedCardTypes(true),
    AllowedCardStatuses(true)]
    Action9,
    [AllowedCardTypes(true),
    AllowedCardStatuses(CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active)]
    Action10,
    [AllowedCardTypes(true),
    AllowedCardStatuses(CardStatus.Inactive, CardStatus.Active)]
    Action11,
    [AllowedCardTypes(true),
    AllowedCardStatuses(CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active)]
    Action12,
    [AllowedCardTypes(true),
    AllowedCardStatuses(CardStatus.Ordered, CardStatus.Inactive, CardStatus.Active)]
    Action13
}