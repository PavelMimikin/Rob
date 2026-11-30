using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Collections;
using Framework.Replication.Data.Dictionary;
using Game.Common;
using Game.Global;
using Game.Targets;
using Models.Data.Settlement.CargoProductionWorkbench;
using Models.Models.CargoProductionWorkbench;
using Models.Models.InteractRaycast;
using Models.Models.Plot;
using Models.Models.PublicId;
using Models.References.CargoProductionWorkbench;
using Utils.RenderersCullingSystem;

namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench
{
	public class CargoProductionWorkbenchUpdater : IUpdater
	{
		private readonly PlotModel _plotModel;

		private readonly CargoProductionWorkbenchSlotDescription _slot;

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> _model;

		private readonly DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> _workbenchesData;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly InputActions _inputActions;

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

		private CargoProductionWorkbenchDescription _description;

		private CargoProductionWorkbenchData _workbenchData;

		private IRegisterDisposable _registerDisposable;

		private CargoProductionWorkbenchView _view;

		private bool _isContentLoading;

		private CargoProductionWorkbenchDescription _loadingContent;

		private bool _skipFirstLookMarker;

		private bool _isMarkerInitialized;

		public CargoProductionWorkbenchUpdater(PlotModel plotModel, CargoProductionWorkbenchSlotDescription slot, GlobalModel globalModel, BattleModel battleModel, Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> model, DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> workbenchesData, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions, ITargetSubsystem targetSubsystem, InteractRaycastModel interactRaycastModel, ReadOnly.Dictionary<int, RenderersCullingRoomModel> buildingRooms, int roomId, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void LoadContent(CargoProductionWorkbenchDescription description)
		{
		}

		private void Create(CargoProductionWorkbenchDescription description, CargoProductionWorkbenchData workbenchData)
		{
		}

		private bool IsContentLoaded(CargoProductionWorkbenchDescription description)
		{
			return false;
		}

		private void Dispose()
		{
		}

		private bool IsPlotOwner()
		{
			return false;
		}

		private CargoProductionWorkbenchDescription GetDescription()
		{
			return null;
		}
	}
}
