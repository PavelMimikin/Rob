using System.Collections.Generic;
using System.Runtime.CompilerServices;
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

namespace Game
{
	public class GameModel : IDevelopGameModel
	{
		private BattleModel _battleModel;

		private RealmModel _realmModel;

		[CompilerGenerated]
		private readonly UserTimeModel _003CUserTimeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UserTimeModel _003CRegionUserTimeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GlobalModel _003CGlobalModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InitedModel _003CUserInitedModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InitedModel _003CRegionUserInitedModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly StartGameModel _003CStartGameModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LoadScreensModel _003CLoadScreensModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ConnectionState _003CConnectionState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReconnectDialogModel _003CReconnectDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MobileConnectionDialogModel _003CMobileConnectionDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReloadAddressablesDialogModel _003CReloadAddressablesDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HardwareWarningDialogModel _003CHardwareWarningDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly NetworkStatusModel _003CNetworkStatusModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReceivedRequestsModel _003CUserReceivedRequestsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReceivedRequestsModel _003CRegionUserReceivedRequestsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IData _003CRegionUserData_003Ek__BackingField;

		public UserTimeModel UserTimeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUserTimeModel_003Ek__BackingField;
			}
		}

		public UserTimeModel RegionUserTimeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserTimeModel_003Ek__BackingField;
			}
		}

		public GlobalModel GlobalModel
		{
			[CompilerGenerated]
			get
			{
				return _003CGlobalModel_003Ek__BackingField;
			}
		}

		public MainMenuGlobalModel MainMenuGlobalModel { get; private set; }

		public InitedModel UserInitedModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUserInitedModel_003Ek__BackingField;
			}
		}

		public InitedModel RegionUserInitedModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserInitedModel_003Ek__BackingField;
			}
		}

		public StartGameModel StartGameModel
		{
			[CompilerGenerated]
			get
			{
				return _003CStartGameModel_003Ek__BackingField;
			}
		}

		public LoadScreensModel LoadScreensModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLoadScreensModel_003Ek__BackingField;
			}
		}

		public ConnectionState ConnectionState
		{
			[CompilerGenerated]
			get
			{
				return _003CConnectionState_003Ek__BackingField;
			}
		}

		public ReconnectDialogModel ReconnectDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CReconnectDialogModel_003Ek__BackingField;
			}
		}

		public MobileConnectionDialogModel MobileConnectionDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMobileConnectionDialogModel_003Ek__BackingField;
			}
		}

		public ReloadAddressablesDialogModel ReloadAddressablesDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CReloadAddressablesDialogModel_003Ek__BackingField;
			}
		}

		public HardwareWarningDialogModel HardwareWarningDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CHardwareWarningDialogModel_003Ek__BackingField;
			}
		}

		public NetworkStatusModel NetworkStatusModel
		{
			[CompilerGenerated]
			get
			{
				return _003CNetworkStatusModel_003Ek__BackingField;
			}
		}

		public ReceivedRequestsModel UserReceivedRequestsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUserReceivedRequestsModel_003Ek__BackingField;
			}
		}

		public ReceivedRequestsModel RegionUserReceivedRequestsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserReceivedRequestsModel_003Ek__BackingField;
			}
		}

		public IData UserData { get; private set; }

		public IData RegionUserData
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserData_003Ek__BackingField;
			}
		}

		BattleModel IDevelopGameModel.BattleModel
		{
			get
			{
				return null;
			}
		}

		RealmModel IDevelopGameModel.RealmModel
		{
			get
			{
				return null;
			}
		}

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
}
