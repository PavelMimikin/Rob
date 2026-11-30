using Framework.Ecs.Message;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Clan
{
	public class ClanLocalization : ScriptableObject
	{
		[field: Header("Notification & Clan Edit & Clan Create")]
		[field: Tooltip("Использование более двух пробелов друг за другом")]
		[field: SerializeField]
		public Text NameCannotBeChangedAnymore { get; private set; }

		[field: SerializeField]
		public Text<int> NameLengthValidation { get; private set; }

		[field: SerializeField]
		public Text NameSpacesValidation { get; private set; }

		[field: SerializeField]
		public Text NameNumbersOnlyValidation { get; private set; }

		[field: SerializeField]
		public Text NameInvalidCharsValidation { get; private set; }

		[field: SerializeField]
		public Text TagOccupiedValidation { get; private set; }

		[field: SerializeField]
		public Text<int>.ReadOnly TagLengthValidation { get; private set; }

		[field: SerializeField]
		public Text TagInvalidCharsValidation { get; private set; }

		[field: SerializeField]
		public Text NameOccupiedValidation { get; private set; }

		[field: SerializeField]
		public Text<Money, string>.ReadOnly ClanCreateConfirmationButton { get; private set; }

		[field: SerializeField]
		public Text ClanEditConfirmationButton { get; private set; }

		[field: SerializeField]
		public LocalizedString NotEnoughMoneyNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString YouAreNotInClan { get; private set; }

		[field: SerializeField]
		public LocalizedString InviteInCityNotAvailable { get; private set; }

		[field: Tooltip("Недоступно приглашение по причине не подходящему по званию")]
		[field: SerializeField]
		public LocalizedString HasNotRightsToInvite { get; private set; }

		[field: Tooltip("При одобрение заявки на вступление, может оказаться, что клан полностью заполнился.")]
		[field: SerializeField]
		public LocalizedString MembersLimitNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString UserRequestsLimitNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanRequestsLimitNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString UserNotFoundValidation { get; private set; }

		[field: SerializeField]
		public LocalizedString UserInClanValidation { get; private set; }

		[field: SerializeField]
		public LocalizedString UserInvitesLimitValidation { get; private set; }

		[field: Tooltip("Общая ошибка, когда по какой то технической причине запрос не выполнился")]
		[field: SerializeField]
		public LocalizedString ClanRequestsErrorNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanNotFoundNotification { get; private set; }

		[field: Tooltip("При одобрение заявки на вступление, может оказаться, что игрок уже находится в клане / в процессе вступления в клан")]
		[field: SerializeField]
		public LocalizedString UserBusyNotification { get; private set; }

		[field: Tooltip("При одобрение заявки на вступление, может оказаться, что заявка не прошла валидацию")]
		[field: SerializeField]
		public LocalizedString JoinErrorNotification { get; private set; }

		[field: Tooltip("При одобрение заявки на вступление, может оказаться, что заявка не прошла валидацию")]
		[field: SerializeField]
		public LocalizedString EnterTypeErrorNotification { get; private set; }

		[field: Tooltip("При отправке приглашения игроку, может оказаться, что у него кулдаун на вступление")]
		[field: SerializeField]
		public LocalizedString UserJoinCooldownNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString KickHimselfAsLeaderNotAvailableNotification { get; private set; }

		[field: Tooltip("При изменении звания соклановцу может оказаться, что звание соклановца выше или равно твоему званию")]
		[field: SerializeField]
		public LocalizedString SetRankValidationNotification { get; private set; }

		[field: Tooltip("При исключении соклановца может оказаться, что звание соклановца выше или равно твоему званию")]
		[field: SerializeField]
		public LocalizedString KickByRankValidationNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString BetAlreadyPlacedValidationNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString BetTimeValidationNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString ChangeEmblemCooldownNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString SuccessfullyJoined { get; private set; }

		[field: Header("Titles")]
		[field: Tooltip("Недоступны заявки по причине не подходящему по званию")]
		[field: SerializeField]
		public LocalizedString ClanRequestsNotAvailable { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanRequestsIsEmpty { get; private set; }

		[field: Header("Participants")]
		[field: SerializeField]
		public LocalizedString NicknameHimself { get; private set; }

		[field: SerializeField]
		public LocalizedString ParticipantStatusInRealm { get; private set; }

		[field: SerializeField]
		public LocalizedString ParticipantIsOnClanBattle { get; private set; }

		[field: Header("ModalLeaveDialog")]
		[field: SerializeField]
		public LocalizedString ModalLeaveHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString ModalLeaveDescription { get; private set; }

		[field: Header("ModalMakeLeader")]
		[field: SerializeField]
		public LocalizedString ModalMakeLeaderHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString ModalMakeLeaderDescription { get; private set; }

		[field: Header("ModalKickDialog")]
		[field: SerializeField]
		public LocalizedString ModalKickHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString ModalKickDescription { get; private set; }

		[field: Header("ModalInviteDialog")]
		[field: SerializeField]
		public LocalizedString ModalInviteHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString ModalInviteButton { get; private set; }

		[field: SerializeField]
		public LocalizedString PublicIdLengthValidation { get; private set; }

		[field: SerializeField]
		public LocalizedString PublicIdMaxValueValidation { get; private set; }

		[field: SerializeField]
		public LocalizedString OnlyPositiveValueValidation { get; private set; }

		[field: SerializeField]
		public LocalizedString PublicIdOnlyNumbersValidation { get; private set; }

		[field: SerializeField]
		public LocalizedString InviteSentNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString SelfInviteValidation { get; private set; }

		[field: Header("ModalTransferCoinsDialog")]
		[field: SerializeField]
		public LocalizedString ModalTransferCoinsHeader { get; private set; }

		[field: SerializeField]
		public Text ModalTransferCoinsDescription { get; private set; }

		[field: SerializeField]
		public Text ModalTransferCoinsNotEnoughMoney { get; private set; }

		[field: Header("ModalChooseTimeDialog")]
		[field: SerializeField]
		public LocalizedString ModalChooseTimeHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString ModalChooseTimeDescription { get; private set; }

		[field: SerializeField]
		public Text<System.TimeSpan>.ReadOnly AppointmentTime { get; private set; }

		[field: Header("ModalVehicleEnterDialog")]
		[field: SerializeField]
		public LocalizedString ModalNoneVehicleHeader { get; private set; }

		[field: SerializeField]
		public Text ModalNoneVehicleDescription { get; private set; }

		[field: Header("ClanBattle")]
		[field: SerializeField]
		public LocalizedString ClanAppointmentRankValidation { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanBattleJoinCooldown { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanBattleJoinUnavailableByRole { get; private set; }

		[field: Header("ClanCoins")]
		[field: SerializeField]
		public Text ClanTransferCoinsNotEnough { get; private set; }

		[field: SerializeField]
		public Text<Money>.ReadOnly ClanTransferCoinsNotLessMin { get; private set; }

		[field: Header("ClanProtection")]
		[field: SerializeField]
		[field: Tooltip("При исчерпании количества попыток на смену времени защиты объекта")]
		public Text<long>.ReadOnly AttemptsLimit { get; private set; }

		[field: Header("ClanBet")]
		[field: SerializeField]
		public LocalizedString ModalCancelBetHeader { get; private set; }

		[field: SerializeField]
		public Text ModalCancelBetDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString ModalCancelBetConfirm { get; private set; }

		[field: SerializeField]
		public LocalizedString ModalCancelBetCancel { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanCancelBet { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanConquest { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanConquestShort { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanBetAlreadyHasBetValidation { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanAlreadyProtect { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanAlreadyProtectNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString BetHasBeenMade { get; private set; }

		[field: Header("Common")]
		[field: SerializeField]
		public LocalizedString NotEnoughRights { get; private set; }

		public LocalizedString GetError<T>(string resultAsLeft) where T : IMessage
		{
			return null;
		}

		public LocalizedString GetError(string resultAsLeft, string messageName)
		{
			return null;
		}
	}
}
