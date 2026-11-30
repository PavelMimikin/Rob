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
using Models.Data.Settlement.CargoOpenWorkbench;
using Models.Models.CargoOpenWorkbench;
using Models.Models.CargoWorkbenches;
using Models.Models.InteractRaycast;
using Models.Models.Plot;
using Models.Models.PublicId;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoWorkbench;
using Network.Connection;
using Utils.RenderersCullingSystem;

namespace Game.Battle.SettlementBuilder
{
	public class CargoOpenWorkbenchUpdater : IUpdater
	{
		private readonly PlotModel _plotModel;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly InputActions _inputActions;

		private readonly CargoWorkbenchesModel<CargoOpenWorkbenchModel> _cargoOpenWorkbenchesModel;

		private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> _workbenchesData;

		private readonly PlotBuildingCargoWorkbenchSlotDescription _plotBuildingCargoWorkbenchSlotDescription;

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly IRoomConnection _battleRoomConnection;

		private readonly GlobalScreenContent _globalScreenContent;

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

		private CargoOpenWorkbenchDescription _description;

		private CargoOpenWorkbenchData _workbenchData;

		private CargoOpenWorkbenchView _view;

		private bool _isContentLoading;

		private CargoOpenWorkbenchDescription _loadingContent;

		private bool _isMarkerInitialized;

		private bool _skipFirstLookMarker;

		public CargoOpenWorkbenchUpdater(PlotModel plotModel, GlobalModel globalModel, BattleModel battleModel, CargoWorkbenchesModel<CargoOpenWorkbenchModel> cargoOpenWorkbenchesModel, DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> workbenchesData, PlotBuildingCargoWorkbenchSlotDescription plotBuildingCargoWorkbenchSlotDescription, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, IRoomConnection battleRoomConnection, ITargetSubsystem targetSubsystem, InputActions inputActions, InteractRaycastModel interactRaycastModel, ReadOnly.Dictionary<int, RenderersCullingRoomModel> buildingRooms, int roomId, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private CargoOpenWorkbenchDescription GetCargoOpenWorkbenchDescription()
		{
			return null;
		}

		private bool IsContentLoaded(CargoOpenWorkbenchDescription description)
		{
			return false;
		}

		private void LoadContent(CargoOpenWorkbenchDescription description)
		{
		}

		private void Create(CargoOpenWorkbenchDescription description, CargoOpenWorkbenchData workbenchData)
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
