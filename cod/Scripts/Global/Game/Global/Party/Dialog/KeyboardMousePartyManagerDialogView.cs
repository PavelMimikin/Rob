using System.Collections.Generic;
using Game.Global.UI;
using Game.Global.UI.SliceScroll;
using UI;
using UnityEngine;

namespace Game.Global.Party.Dialog
{
	public class KeyboardMousePartyManagerDialogView : PartyManagerDialogView
	{
		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public List<ChosenTabView<PartyManagerTab>> Tabs { get; private set; }

		[field: Header("Party Tab")]
		[field: SerializeField]
		public GameObject PartyTabContent { get; private set; }

		[field: SerializeField]
		public InputTextView InputTextView { get; private set; }

		[field: Header("Steam Tab")]
		[field: SerializeField]
		public GameObject SteamFriendsTabContent { get; private set; }

		[field: SerializeField]
		public Transform SteamFriendsContainer { get; private set; }

		[field: SerializeField]
		public SliceScrollView SteamFriendsScrollView { get; private set; }

		[field: SerializeField]
		public GameObject SteamNoFriendsText { get; private set; }

		[field: SerializeField]
		public TextLabel<string, int> SteamFriendsRealmLabel { get; private set; }

		public void SetTab(PartyManagerTab currentTab)
		{
		}
	}
}
