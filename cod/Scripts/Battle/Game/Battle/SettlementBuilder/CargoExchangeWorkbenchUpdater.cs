using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Collections;
using Framework.Replication.Data.Dictionary;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Locations;
using Game.Targets;
using Models.Data.Settlement.CargoExchangeWorkbench;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoWorkbenches;
using Models.Models.InteractRaycast;
using Models.Models.Plot;
using Models.Models.PublicId;
using Models.References.CargoExchangeWorkbench;
using Models.References.CargoWorkbench;
using Utils.RenderersCullingSystem;

namespace Game.Battle.SettlementBuilder
{
	public class CargoExchangeWorkbenchUpdater : IUpdater
	{
		private readonly PlotModel _plotModel;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly BattleModel _battleModel;

		private readonly InputActions _inputActions;

		private readonly CargoWorkbenchesModel<CargoExchangeWorkbenchModel> _cargoExchangeWorkbenchesModel;

		private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> _workbenchesData;

		private readonly PlotBuildingCargoWorkbenchSlotDescription _plotBuildingCargoWorkbenchSlotDescription;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly GlobalModel _globalModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly GlobalLocalizationKeys _localizationKeys;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly PublicIdModel _publicIdModel;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly InteractRaycastModel _interactRaycastModel;

		private readonly UpdaterPool _updaterPool;

		private readonly ReadOnly.Dictionary<int, RenderersCullingRoomModel> _buildingRooms;

		private readonly int _roomId;

		private IUpdater _updater;

		private IStoppedUpdater _roomUpdater;

		private IUpdater _markerUpdater;

		private IRegisterDisposable _registerDisposable;

		private CargoExchangeWorkbenchDescription _description;

		private CargoExchangeWorkbenchData _workbenchData;

		private CargoExchangeWorkbenchView _view;

		private bool _isContentLoading;

		private CargoExchangeWorkbenchDescription _loadingContent;

		private bool _isMarkerInitialized;

		private bool _skipFirstLookMarker;

		public CargoExchangeWorkbenchUpdater(PlotModel plotModel, GlobalModel globalModel, BattleModel battleModel, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> cargoExchangeWorkbenchesModel, DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> workbenchesData, PlotBuildingCargoWorkbenchSlotDescription plotBuildingCargoWorkbenchSlotDescription, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, GlobalLocalizationKeys localizationKeys, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, InputActions inputActions, InteractRaycastModel interactRaycastModel, ReadOnly.Dictionary<int, RenderersCullingRoomModel> buildingRooms, int roomId, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private CargoExchangeWorkbenchDescription GetCargoExchangeWorkbenchDescription()
		{
			return null;
		}

		private bool IsContentLoaded(CargoExchangeWorkbenchDescription description)
		{
			return false;
		}

		private void LoadContent(CargoExchangeWorkbenchDescription description)
		{
		}

		private void Create(CargoExchangeWorkbenchDescription description, CargoExchangeWorkbenchData workbenchData)
		{
		}

		private bool IsPlotOwner()
		{
			return false;
		}

		private void Dispose()
		{
		}
	}
}
