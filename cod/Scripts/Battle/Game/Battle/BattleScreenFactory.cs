using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Buffs;
using Game.Battle.Map;
using Game.Common;
using Game.Global;
using Game.Global.Models.Screens;
using Game.Global.UI;
using Game.Global.UserInited;
using Game.Locations;
using Game.Shared;
using Game.Shared.Models.Screens;
using GameStates;
using Inputs;
using Models.Models.CrouchStandUp;
using Models.Models.InteractRaycast;
using Models.References;
using Network.Config;
using Network.Connections;

namespace Game.Battle
{
	public class BattleScreenFactory : ScreenFactory
	{
		[Flags]
		public enum Tag
		{
			None = 0,
			CloseOnDeathOrArrested = 1,
			InterruptOnActive = 4,
			CloseOnKnockout = 0x10,
			CloseOnHandcuffActive = 0x20,
			CloseOnKnockoutStart = 0x40,
			CloseOnExternalInfluences = 0x80
		}

		[CompilerGenerated]
		private sealed class _003CGetBattleDialogUpdaters_003Ed__25 : IEnumerable<IUpdater>, IEnumerable, IEnumerator<IUpdater>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private IUpdater _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private Tag tags;

			public Tag _003C_003E3__tags;

			private ScreenModel model;

			public ScreenModel _003C_003E3__model;

			public BattleScreenFactory _003C_003E4__this;

			IUpdater IEnumerator<IUpdater>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGetBattleDialogUpdaters_003Ed__25(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<IUpdater> IEnumerable<IUpdater>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private readonly GlobalModel _globalModel;

		private readonly IInitedModel _regionUserInitedModel;

		private readonly BattleModel _battleModel;

		private readonly BattleModeDescription _battleMode;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly BuiltInScreenContent _builtInScreenContent;

		private readonly InputActions _inputActions;

		private readonly UpdaterPool _updaterPool;

		private readonly InputHandlersManager _inputHandlersManager;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly IRoomConnections _roomConnections;

		private readonly RoomConnectionInfo _battleConnectionInfo;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UiContainersView _uiContainersView;

		private readonly IScheduler _scheduler;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly InteractRaycastModel _interactRaycastModel;

		private readonly GameConfig _gameConfig;

		private readonly IReadOnlyList<BuildingMapMarkerModel> _buildingMapMarkerModels;

		private readonly BattleBuffAdapter _battleBuffAdapter;

		public BattleScreenFactory(GlobalModel globalModel, IInitedModel regionUserInitedModel, BattleModel battleModel, BattleModeDescription battleMode, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, BuiltInScreenContent builtInScreenContent, InputActions inputActions, UpdaterPool updaterPool, InputHandlersManager inputHandlersManager, NetworkStatusModel networkStatusModel, IRoomConnections roomConnections, RoomConnectionInfo battleConnectionInfo, CrouchStandUpModel crouchStandUpModel, IBattleEntitiesModel battleEntitiesModel, UiContainersView uiContainersView, IScheduler scheduler, LocationScreenViewModel locationScreenViewModel, InteractRaycastModel interactRaycastModel, GameConfig gameConfig)
		{
		}

		private void Add(ScreenModel model, Func<ValueTuple<IUpdater, IRegisterDisposable>> action, Tag tags)
		{
		}

		[IteratorStateMachine(typeof(_003CGetBattleDialogUpdaters_003Ed__25))]
		private IEnumerable<IUpdater> GetBattleDialogUpdaters(ScreenModel model, Tag tags)
		{
			return null;
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateInventoryDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateUnlockDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateMapDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreatePartyManagerDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateDeathDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreatePlayerContextMenu()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateEmotionDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateLaptopDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateLandOwnershipDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateAchievementsDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateVendorTreeDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateRouletteDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateTalkDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateModalDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateSettingDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateSideMenuDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateCodexDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateMailDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreatePopupNotificationDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreatePopupClanDialogModel()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateClanSettingsDialogModel()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateClanDialogModel()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateClanSearchDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateClanRankDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateClanInvitePopupView()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreatePoliceReinforcementInvitePopupView()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateClanBattleDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateClanBattleEnterDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateCargoExchangerDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateCurrencyExchangeDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateTaxCollectionDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateSkinCenterDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateBattlePassPremiumDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateReputationDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateRentPlotInfoDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateOpenBankAccountInfoDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateClanDefendInfoDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreatePopUpPresentationDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateChatDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateBlackListDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreatePrisonAccusationDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateSwitchRealmDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateTattooUnlockDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateBarterTraderDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateCopEquipDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateTutorialFinishDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}
	}
}
