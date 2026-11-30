using System;
using TMPro;
using UI;
using UnityEngine;

namespace Game.Global.UI.SideMenu.Dialog.View
{
	public class SideMenuDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public PointerButtonView BackgroundView { get; private set; }

		[field: SerializeField]
		public TextLabel<string, string> Nickname { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI PlayerPublicId { get; private set; }

		[field: SerializeField]
		public MenuRealmInfoView RealmInfo { get; private set; }

		[field: SerializeField]
		public ButtonsView ButtonsView { get; private set; }

		[field: SerializeField]
		public GameObject VipPlate { get; private set; }

		[field: SerializeField]
		public TextLabel<TimeSpan> VipTimer { get; private set; }
	}
}
