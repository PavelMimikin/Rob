using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Collections;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.Plot;
using Models.Models.PrimitiveModel;
using Models.Models.PublicId;
using Models.Models.Shelving;
using Models.References.Builder;
using Models.References.Location;
using Models.References.Shelving;
using Utils.RenderersCullingSystem;

namespace Game.Battle.Entities.Shelving
{
	public class ShelvingEntityUpdater : IUpdater
	{
		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly IPrimitiveModel<ShelvingDescription> _shelvingSlotModel;

		private readonly ShelvingModel _shelvingModel;

		private readonly OrientedPoint _shelvingPoint;

		private readonly ShelvingEntityIds _shelvingEntityIds;

		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly PlotModel _plotModel;

		private readonly PublicIdModel _publicIdModel;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly ReadOnly.Dictionary<int, RenderersCullingRoomModel> _buildingRooms;

		private readonly int _roomId;

		private readonly UpdaterPool _updaterPool;

		private IUpdater _updater;

		private IStoppedUpdater _roomUpdater;

		private IUpdater _markerUpdater;

		private IRegisterDisposable _registerDisposable;

		private ShelvingDescription _description;

		private ShelvingEntityView _view;

		private bool _isContentLoading;

		private bool _needDispose;

		private bool _needFirstLookMarker;

		public ShelvingEntityUpdater(LocationScreenViewModel locationScreenViewModel, IPrimitiveModel<ShelvingDescription> shelvingSlotModel, ShelvingModel shelvingModel, OrientedPoint shelvingPoint, ShelvingEntityIds shelvingEntityIds, BattleModel battleModel, GlobalModel globalModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRegisterDisposable plotEntityRegisterDisposable, ITargetSubsystem targetSubsystem, PlotModel plotModel, ReadOnly.Dictionary<int, RenderersCullingRoomModel> buildingRooms, int roomId, UpdaterPool updaterPool)
		{
		}

		public void Update()
		{
		}

		private bool IsContentLoaded(ShelvingDescription description)
		{
			return false;
		}

		private void TryAddToShelvingLoad(ShelvingDescription description)
		{
		}

		private void Create(ShelvingDescription description)
		{
		}

		private void AddMarker()
		{
		}

		private void Dispose()
		{
		}
	}
}
