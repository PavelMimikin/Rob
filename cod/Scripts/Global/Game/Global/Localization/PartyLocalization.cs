using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Localization
{
	[CreateAssetMenu(fileName = "PartyLocalization", menuName = "ScriptableObjects/Localizations/PartyLocalization")]
	public class PartyLocalization : ScriptableObject
	{
		[field: Header("Notifications")]
		[field: SerializeField]
		public LocalizedString PartyChangeNotAllowedInRobbery { get; private set; }

		[field: SerializeField]
		public LocalizedString CantInviteYourself { get; private set; }

		[field: SerializeField]
		public LocalizedString PlayerAlreadyInParty { get; private set; }

		[field: SerializeField]
		public LocalizedString PlayerAlreadyInvited { get; private set; }

		[field: SerializeField]
		public LocalizedString ErrorOccured { get; private set; }

		[field: SerializeField]
		public Text PlayerInParty { get; private set; }

		[field: SerializeField]
		public LocalizedString PlayerIsOffline { get; private set; }

		[field: SerializeField]
		public LocalizedString PlayerNotFound { get; private set; }

		[field: SerializeField]
		public LocalizedString PlayerInvited { get; private set; }

		[field: SerializeField]
		public LocalizedString CanNotKickCaseUserInRobbery { get; private set; }

		[field: SerializeField]
		public LocalizedString CanNotChangeLeaderCaseUserInRobbery { get; private set; }

		[field: SerializeField]
		public LocalizedString CanNotInviteCaseUserInRobbery { get; private set; }

		[field: SerializeField]
		public LocalizedString CantLeavePartyNow { get; private set; }

		[field: SerializeField]
		public LocalizedString PlayerDeclinedInvite { get; private set; }

		[field: SerializeField]
		public LocalizedString PartyMemberNotReady { get; private set; }

		[field: SerializeField]
		public LocalizedString CanNotHasPartyInClanBattle { get; private set; }

		[field: SerializeField]
		public LocalizedString CanNotInviteCaseUserInClanBattle { get; private set; }

		[field: SerializeField]
		public LocalizedString CanNotOpenPartyDialogWhileArrested { get; private set; }

		[field: Header("Modal Dialog")]
		[field: SerializeField]
		public LocalizedString ConfirmKickButtonCancel { get; private set; }

		[field: SerializeField]
		public LocalizedString ConfirmKickButtonOk { get; private set; }

		[field: SerializeField]
		public LocalizedString ConfirmKickDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString ConfirmKickTitle { get; private set; }

		[field: SerializeField]
		public Text EnterPublicIdPlaceholder { get; private set; }

		[field: Header("Validation")]
		[field: SerializeField]
		public Text PartyFullValidation { get; private set; }
	}
}
