using Content.ContentWrappers;
using Game.Battle;
using Game.ClientBuildInspector;
using Game.Common;
using Game.ExitScreen;
using Game.GameStartScreen;
using Game.Global;
using Game.Global.UI;
using Game.HardwareWarningDialog;
using Game.MainMenu;
using Game.MobileConnectionDialog;
using Game.Realm;
using Game.ReconnectScreen;
using Game.ReloadAddressablesDialog;
using Game.Screens.MainLogoScreen;
using Game.Start;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;

namespace Start
{
	public class ViewContainer : MonoBehaviour, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReferenceT<MainMenuScreenContent> _mainMenuScreenContent;

		[SerializeField]
		private AssetReferenceT<BattleScreenContent> _battleScreenContent;

		[SerializeField]
		private AssetReferenceT<RealmScreenContent> _realmScreenContent;

		[SerializeField]
		private AssetReferenceT<GlobalScreenContent> _globalScreenContent;

		[SerializeField]
		private AssetReferenceT<StartGameScreenContent> _startGameScreenContent;

		[field: SerializeField]
		public BuiltInScreenContent BuiltInScreenContent { get; private set; }

		[field: SerializeField]
		public LogoScreenView LogoScreenView { get; private set; }

		[field: SerializeField]
		public LoadingScreenView LoadingView { get; private set; }

		[field: SerializeField]
		public ReconnectScreenView ReconnectScreenView { get; private set; }

		[field: SerializeField]
		public ErrorScreenView ErrorScreenView { get; private set; }

		[field: SerializeField]
		public BanScreenView BanScreenView { get; private set; }

		[field: SerializeField]
		public MaintenanceScreenView MaintenanceScreenView { get; private set; }

		[field: SerializeField]
		public ClientBuildInspectorView ClientBuildInspectorView { get; private set; }

		[field: SerializeField]
		[field: Header("Dialog Views")]
		public MobileConnectionDialogView MobileConnectionDialogView { get; private set; }

		[field: SerializeField]
		public ReloadAddressablesDialogView ReloadAddressablesDialogView { get; private set; }

		[field: SerializeField]
		public HardwareWarningDialogView HardwareWarningDialogView { get; private set; }

		[field: SerializeField]
		[field: Space]
		public UiContainersView UiContainers { get; private set; }

		[field: SerializeField]
		public GameObject MainEventObject { get; private set; }

		[field: SerializeField]
		public Options Options { get; private set; }

		[field: SerializeField]
		public EventSystem EventSystem { get; private set; }

		[field: SerializeField]
		public SaveSlotSelector SaveSlotSelector { get; private set; }

		public NotInstantiateLoadedContent<MainMenuScreenContent> MainMenuScreenContent { get; private set; }

		public NotInstantiateLoadedContent<BattleScreenContent> BattleScreenContent { get; private set; }

		public NotInstantiateLoadedContent<RealmScreenContent> RealmScreenContent { get; private set; }

		public NotInstantiateLoadedContent<GlobalScreenContent> GlobalScreenContent { get; private set; }

		public NotInstantiateLoadedContent<StartGameScreenContent> StartGameScreenContent { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
