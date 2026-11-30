using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Chat
{
	public class ChatLocalization : ScriptableObject
	{
		[field: SerializeField]
		public Text<string, string, long> SenderNickname { get; private set; }

		[field: SerializeField]
		public Text SenderSelf { get; private set; }

		[field: SerializeField]
		public Text<string, string> SenderColor { get; private set; }

		[field: SerializeField]
		public Text LimitError { get; private set; }

		[field: SerializeField]
		public Text OfflineError { get; private set; }

		[field: SerializeField]
		public Text ValidationError { get; private set; }

		[field: SerializeField]
		public Text ReadonlyChatInputWarning { get; private set; }

		[field: SerializeField]
		public Text UnavailableChatInputWarning { get; private set; }

		[field: SerializeField]
		public Text<long>.ReadOnly RestrictedChatInputWarning { get; private set; }

		[field: SerializeField]
		public Text<long>.ReadOnly CooldownChatInputWarning { get; private set; }

		[field: SerializeField]
		public Text CooldownError { get; private set; }

		[field: SerializeField]
		public Text SpamError { get; private set; }

		[field: SerializeField]
		public Text NotFoundError { get; private set; }

		[field: Header("Names")]
		[field: SerializeField]
		public Text BattleChatName { get; private set; }

		[field: SerializeField]
		public Text PartyChatName { get; private set; }

		[field: SerializeField]
		public Text PrivateChatName { get; private set; }

		[field: SerializeField]
		public Text ClanChatName { get; private set; }

		[field: SerializeField]
		public Text PoliceChatName { get; private set; }

		[field: SerializeField]
		public Text SystemChatName { get; private set; }

		[field: Header("Rules")]
		[field: SerializeField]
		public Text<string>.ReadOnly BattleChatGreetings { get; private set; }

		[field: SerializeField]
		public Text CopsChatGreetings { get; private set; }

		[field: SerializeField]
		public Text ClanChatGreetings { get; private set; }

		[field: SerializeField]
		public Text PartyChatGreetings { get; private set; }

		[field: Header("Battle")]
		[field: SerializeField]
		public Text<string, string, long> CriminalFled { get; private set; }

		[field: SerializeField]
		public Text<string, string, long> CriminalNeutralized { get; private set; }

		[field: SerializeField]
		public Text<string, string, long, Money> CriminalWantedForArrest { get; private set; }

		[field: SerializeField]
		public Text<string, string, long> CriminalWantedForInfo { get; private set; }

		[field: SerializeField]
		public Text<string, string, long> RobberWasArrested { get; private set; }

		[field: SerializeField]
		public Text SafeDoorIsUnlocking { get; private set; }

		[field: SerializeField]
		public Text SafeDoorHaveUnlocked { get; private set; }

		[field: SerializeField]
		public Text<string, string, long> SettlementOwnerIsGatheringTaxes { get; private set; }

		[field: SerializeField]
		public Text<string> ClanOwnerIsGatheringConquestRewards { get; private set; }

		[field: SerializeField]
		public Text InputUnavailableNotCop { get; private set; }

		[field: Header("Clan")]
		[field: SerializeField]
		public Text<LocalizedString, string, long, Money> AddCoins { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString, string, long, LocalizedString> AddObjectBet { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString, string, long, LocalizedString> RemoveObjectBet { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> ObjectBetWin { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> ObjectBetLose { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> ObjectAppointmentWin { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> ObjectAppointmentLose { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString, string, long> ClanJoin { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString, string, long> ClanKick { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString, string, long> ClanLeave { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString, string, long, LocalizedString> ClanChangeRank { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> AddOwnedClanConquestObject { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> AppointmentWinAddOwnedClanConquestObject { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> AppointmentLoseRemoveOwnedClanConquestObject { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString, string, long, LocalizedString> AddSectorBet { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString, string, long, LocalizedString> RemoveSectorBet { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> SectorBetWin { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> SectorBetLose { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> SectorAppointmentWin { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> SectorAppointmentLose { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> AddOwnedClanConquestSector { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> AppointmentWinAddOwnedClanConquestSector { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> AppointmentLoseRemoveOwnedClanConquestSector { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> AppointmentStarts { get; private set; }

		[field: SerializeField]
		public Text SelfPlotAlarmDescription { get; private set; }

		[field: SerializeField]
		public Text<string, long> UserPlotAlarmDescription { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString, string, long, string> MemberPlotAlarmDescription { get; private set; }

		[field: SerializeField]
		public Text InputUnavailableNotClanMember { get; private set; }

		[field: Header("Party")]
		[field: SerializeField]
		public Text PlayerJoinedParty { get; private set; }

		[field: SerializeField]
		public Text PlayerLeftParty { get; private set; }

		[field: SerializeField]
		public Text<string, string, long> CharacterJoinedParty { get; private set; }

		[field: SerializeField]
		public Text<string, string, long> CharacterLeftParty { get; private set; }

		[field: SerializeField]
		public Text InputUnavailableNotPartyMember { get; private set; }

		[field: Header("Context")]
		[field: SerializeField]
		public Text WritePrivateContextAction { get; private set; }

		[field: SerializeField]
		public Text AddToBlackListContextAction { get; private set; }

		[field: SerializeField]
		public Text InviteToPartyContextAction { get; private set; }

		[field: SerializeField]
		public Text InviteToClanContextAction { get; private set; }

		[field: SerializeField]
		public Text RemoveFromBlackListContextAction { get; private set; }

		[field: SerializeField]
		public Text KickFromPartyContextAction { get; private set; }

		[field: SerializeField]
		public Text KickFromClanContextAction { get; private set; }

		[field: Header("Black list")]
		[field: SerializeField]
		public Text UserAlreadyInBlackListWarning { get; private set; }

		[field: SerializeField]
		public Text CantWriteToUserFromBlackListWarning { get; private set; }

		[field: SerializeField]
		public Text CantAddToUserBecauseOfFilledBlackListWarning { get; private set; }

		[field: SerializeField]
		public Text UserAddedYouToBlackListWarning { get; private set; }

		[field: Header("System")]
		[field: SerializeField]
		public Text<long> Confiscation { get; private set; }

		[field: Header("Realm")]
		[field: SerializeField]
		public Text<LocalizedString, LocalizedString> JoinRealmMessage { get; private set; }

		[field: Header("Prison")]
		[field: SerializeField]
		public Text JoinPrisonMessage { get; private set; }
	}
}
