using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Vehicles.Views;
using Game.Battle.Target;
using Game.Battle.Ui;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Global.UI.Quests;
using Game.Locations;
using Models.References;
using Network.Connection;

namespace Game.Battle.Tutorial
{
	public class BattleTutorialUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly IRoomConnection _battleRoomConnection;

		private readonly BattleModeDescription _battleMode;

		private readonly TargetSubsystemFilters _targetSubsystemFilters;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly QuestTutorialView _questTutorialView;

		private readonly BecomeRobberPanelView _becomeRobberPanelView;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly LocalizationKeys _battleLocalizationKeys;

		private readonly Dictionary<int, VehicleEntityView> _vehicleEntityViews;

		private readonly IRegisterDisposable _registerDisposable;

		private IUpdater[] _updaters;

		private bool _isInitialized;

		public BattleTutorialUpdater(GlobalModel globalModel, BattleModel battleModel, IRoomConnection battleRoomConnection, BattleModeDescription battleMode, TargetSubsystemFilters targetSubsystemFilters, LocationScreenViewModel locationScreenViewModel, GlobalScreenContent globalScreenContent, QuestTutorialView questTutorialView, BecomeRobberPanelView becomeRobberPanelView, GlobalLocalizationKeys globalLocalizationKeys, LocalizationKeys battleLocalizationKeys, Dictionary<int, VehicleEntityView> vehicleEntityViews, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Initialize()
		{
		}
	}
}
