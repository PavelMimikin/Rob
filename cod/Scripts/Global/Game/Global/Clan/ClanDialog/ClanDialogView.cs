using System.Collections.Generic;
using Game.Global.Clan.ClanDialog.AppointmentsContainer;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanDialogView : MonoBehaviour
	{
		[SerializeField]
		private StateGroup _hasEventsState;

		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public List<TabView<ClanTabs>> Tabs { get; private set; }

		[field: SerializeField]
		public List<TabView<ClanMembersTabs>> MembersTabs { get; private set; }

		[field: SerializeField]
		public GameObject[] RequestsNotifications { get; private set; }

		[field: SerializeField]
		public ClanCardInfoView CardInfo { get; private set; }

		[field: SerializeField]
		public ClanFinancesView Finances { get; private set; }

		[field: SerializeField]
		public Transform EventsContainer { get; private set; }

		[field: SerializeField]
		public TextLabel<int, int> ParticipantsCount { get; private set; }

		[field: Header("Containers")]
		[field: SerializeField]
		public ClanInfoContainerView InfoContainer { get; private set; }

		[field: SerializeField]
		public ClanProtectionContainerView ProtectionContainer { get; private set; }

		[field: SerializeField]
		public ClanParticipantsContainerView ParticipantsContainer { get; private set; }

		[field: SerializeField]
		public ClanRequestsContainerView RequestsContainer { get; private set; }

		[field: SerializeField]
		public ClanAppointmentsContainer AppointmentsContainer { get; private set; }

		[field: Header("Available by ranks")]
		[field: SerializeField]
		public GameObject EditClan { get; private set; }

		public void SetHasEvents(bool value)
		{
		}
	}
}
