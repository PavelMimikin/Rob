using System.Collections.Generic;
using ClientCore.ApplyDataUpdater;
using ClientCore.Time;
using Framework.Core.Now;
using Framework.Replication.Data;
using Game.Battle;
using Game.Global;
using Game.Global.UserInited;
using Game.HardwareWarningDialog;
using Game.MainMenu;
using Game.MobileConnectionDialog;
using Game.Realm;
using Game.ReconnectScreen;
using Game.ReloadAddressablesDialog;
using Game.Shared;
using Game.Steam;
using GameStates;
using Models.Data;

namespace Game;

public class GameModel : IDevelopGameModel
{
	private BattleModel _battleModel;

	private RealmModel _realmModel;

	public UserTimeModel UserTimeModel { get; }

	public UserTimeModel RegionUserTimeModel { get; }

	public GlobalModel GlobalModel { get; }

	public MainMenuGlobalModel MainMenuGlobalModel { get; private set; }

	public InitedModel UserInitedModel { get; }

	public InitedModel RegionUserInitedModel { get; }

	public StartGameModel StartGameModel { get; }

	public LoadScreensModel LoadScreensModel { get; }

	public ConnectionState ConnectionState { get; }

	public ReconnectDialogModel ReconnectDialogModel { get; }

	public MobileConnectionDialogModel MobileConnectionDialogModel { get; }

	public ReloadAddressablesDialogModel ReloadAddressablesDialogModel { get; }

	public HardwareWarningDialogModel HardwareWarningDialogModel { get; }

	public NetworkStatusModel NetworkStatusModel { get; }

	public ReceivedRequestsModel UserReceivedRequestsModel { get; }

	public ReceivedRequestsModel RegionUserReceivedRequestsModel { get; }

	public IData UserData { get; private set; }

	public IData RegionUserData { get; }

	BattleModel IDevelopGameModel.BattleModel => null;

	RealmModel IDevelopGameModel.RealmModel => null;

	public GameModel(BuiltInModel builtInModel, INow now, UserClientData userData, RegionUserClientData regionUserData, RealmInfoModel realmInfoModel, IRealmInfoSourceModel realmInfoSourceModel, BuiltInScreenContent builtInScreenContent, InputActions inputActions, ISteamAdapter steamAdapter, IReadOnlyDictionary<string, IReadOnlyList<string>> regionUrls)
	{
	}

	public void SetBattleModel(BattleModel battleModel)
	{
	}

	public void SetRealmModel(RealmModel realmModel)
	{
	}
}
