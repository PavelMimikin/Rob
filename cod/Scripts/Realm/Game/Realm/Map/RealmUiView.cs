using Game.Global.Chat;
using Game.Global.Clan.ClanShowdown;
using Game.Global.ModalDialog.Button;
using Game.Global.PopupNotificationDialog;
using Game.Global.UI.Camera;
using Game.Global.UI.Quests;
using Game.Realm.Map.ServerName;
using Game.Realm.Map.Zoom;
using Game.Realm.Sectors;
using Game.Realm.UI;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Realm.Map
{
	public class RealmUiView : MonoBehaviour
	{
		[field: SerializeField]
		public RealmZoomView ZoomView { get; private set; }

		[field: SerializeField]
		public CameraClickInputView CameraClickInput { get; private set; }

		[field: SerializeField]
		public CameraDragInputView CameraDragInput { get; private set; }

		[field: SerializeField]
		public RectTransform LocationMarkersContainer { get; private set; }

		[field: SerializeField]
		public RectTransform AdditionalMarkersContainer { get; private set; }

		[field: SerializeField]
		public ClanShowdownIconUiView ClanShowdownIconUiView { get; private set; }

		[field: SerializeField]
		public IconNotificationView TaxIconNotificationView { get; private set; }

		[field: SerializeField]
		public RealmHudActiveView HudActiveView { get; private set; }

		[field: SerializeField]
		public RealmMapCanvas ZoomInCanvas { get; private set; }

		[field: SerializeField]
		public RealmSectorNameUiView SectorName { get; private set; }

		[field: SerializeField]
		public ChatHudView ChatHudView { get; private set; }

		[field: SerializeField]
		public QuestTutorialView QuestView { get; private set; }

		[field: SerializeField]
		public RealmInfoView RealmInfoView { get; private set; }

		[field: SerializeField]
		public GameObject PlotAlarmView { get; private set; }

		[field: Header("Локации")]
		[field: SerializeField]
		public ButtonView HomeLocation { get; private set; }

		[field: SerializeField]
		public ButtonView TradeLocation { get; private set; }

		[field: SerializeField]
		public ButtonView HubLocation { get; private set; }

		[field: SerializeField]
		public ButtonView CityLocation { get; private set; }

		[field: SerializeField]
		public HighlightAnimationView LocationHighlighter { get; private set; }

		[field: Space]
		[field: SerializeField]
		public StateGroup HasHomeState { get; private set; }
	}
}
