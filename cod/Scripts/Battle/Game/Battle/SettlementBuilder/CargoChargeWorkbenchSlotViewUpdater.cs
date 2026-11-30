using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Collections;
using Framework.Replication.Data.Dictionary;
using Game.Global;
using Game.Targets;
using Models.Data.Settlement.CargoChargeWorkbench;
using Models.Models.CargoChargeWorkbenches;
using Models.Models.Plot;
using Models.Models.PublicId;
using Models.References.CargoChargeWorkbench;
using Utils.RenderersCullingSystem;

namespace Game.Battle.SettlementBuilder
{
	public class CargoChargeWorkbenchSlotViewUpdater : UpdaterPoolItem, IUpdater
	{
		private PlotModel _plotModel;

		private PlotBuildingCargoChargeWorkbenchSlotDescription _slot;

		private CargoChargeWorkbenchesModel _model;

		private DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> _workbenchesData;

		private BattleScreenContent _battleScreenContent;

		private GlobalModel _globalModel;

		private BattleModel _battleModel;

		private ITargetSubsystem _targetSubsystem;

		private ScopesLoadingModel _scopesLoadingModel;

		private PublicIdModel _publicIdModel;

		private UpdaterPool _updaterPool;

		private ReadOnly.Dictionary<int, RenderersCullingRoomModel> _buildingRooms;

		private int _roomId;

		private CargoChargeWorkbenchDescription _description;

		private CargoChargeWorkbenchData _workbenchData;

		private IRegisterDisposable _registerDisposable;

		private CargoChargeWorkbenchView _view;

		private IUpdater _updater;

		private IStoppedUpdater _roomUpdater;

		private IUpdater _markerUpdater;

		private bool _isContentLoading;

		private CargoChargeWorkbenchDescription _loadingContent;

		private bool _isMarkerInitialized;

		private bool _skipFirstLookMarker;

		public CargoChargeWorkbenchSlotViewUpdater Init(PlotModel plotModel, PlotBuildingCargoChargeWorkbenchSlotDescription slot, CargoChargeWorkbenchesModel model, DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> workbenchesData, BattleScreenContent battleScreenContent, GlobalModel globalModel, BattleModel battleModel, ITargetSubsystem targetSubsystem, ReadOnly.Dictionary<int, RenderersCullingRoomModel> buildingRooms, int roomId, UpdaterPool updaterPool)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void LoadContent(CargoChargeWorkbenchDescription description)
		{
		}

		private void Create(CargoChargeWorkbenchDescription description, CargoChargeWorkbenchData workbenchData)
		{
		}

		private bool IsContentLoaded(CargoChargeWorkbenchDescription description)
		{
			return false;
		}

		private void DestroyContent()
		{
		}

		private bool IsPlotOwner()
		{
			return false;
		}

		private CargoChargeWorkbenchDescription GetDescription()
		{
			return null;
		}

		void IUpdater.Update()
		{
		}
	}
}
