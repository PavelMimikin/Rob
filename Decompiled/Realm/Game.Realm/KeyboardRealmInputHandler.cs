using Core.Updater;
using Game.Global;
using Game.Global.Clan;
using Game.Global.Clan.Model;
using Game.Realm.ConquestSector.Model;
using Game.Realm.Map;
using Game.Realm.Map.Camera;
using Game.Realm.Sectors;
using Game.Shared.Models;
using Game.UI;
using Inputs;
using Models.References.Location;

namespace Game.Realm;

public class KeyboardRealmInputHandler : IInputHandler
{
	private readonly RealmModel _realmModel;

	private readonly ConquestSectorDialogModel _conquestSectorDialogModel;

	private readonly ClanModel _clanModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly ClanLocalization _clanLocalization;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public KeyboardRealmInputHandler(GlobalModel globalModel, InputActions inputActions, RealmModel realmModel, KeyboardRealmUiView uiView, ClickableItemsModel<LocationDescription> markerItems, RealmScreenView realmScreenView, RealmGridView realmGridView, RealmScreenContent realmScreenContent, MapCameraSettingsViewDescription cameraSettings)
	{
	}

	private void OnSelect(LocationDescription description)
	{
	}
}
