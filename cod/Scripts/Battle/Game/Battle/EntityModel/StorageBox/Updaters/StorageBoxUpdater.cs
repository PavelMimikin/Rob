using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Collections;
using Game.Battle.EntityModel.StorageBox.Views;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.DescriptionModel;
using Models.Models.Plot;
using Models.Models.PrimitiveModel;
using Models.Models.PublicId;
using Models.Models.StorageBox;
using Models.References.Builder;
using Models.References.Location;
using Models.References.Storage;
using Utils.RenderersCullingSystem;

namespace Game.Battle.EntityModel.StorageBox.Updaters
{
	public class StorageBoxUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IPrimitiveModel<StorageDescription> _storageSlotModel;

		private readonly StorageBoxModel _storageBoxModel;

		private readonly OrientedPoint _storagePoint;

		private readonly StorageEntityIds _storageEntityIds;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly PlotModel _plotModel;

		private readonly DescriptionModel<LocationStorageDescription> _descriptionModel;

		private readonly PublicIdModel _publicIdModel;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly ReadOnly.Dictionary<int, RenderersCullingRoomModel> _buildingRooms;

		private readonly int _roomId;

		private readonly UpdaterPool _updaterPool;

		private IUpdater _updater;

		private IStoppedUpdater _roomUpdater;

		private IUpdater _markerUpdater;

		private RegisterDisposable _registerDisposable;

		private StorageDescription _description;

		private StorageBoxView _view;

		private bool _isContentLoading;

		private bool _needDispose;

		private bool _needFirstLookMarker;

		public StorageBoxUpdater(GlobalModel globalModel, BattleModel battleModel, IPrimitiveModel<StorageDescription> storageSlotModel, StorageBoxModel storageBoxModel, OrientedPoint storagePoint, StorageEntityIds storageEntityIds, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable parentRegisterDisposable, LocationScreenViewModel locationScreenViewModel, PlotModel plotModel, ReadOnly.Dictionary<int, RenderersCullingRoomModel> buildingRooms, int roomId, UpdaterPool updaterPool)
		{
		}

		public void Update()
		{
		}

		private bool IsContentLoaded(StorageDescription description)
		{
			return false;
		}

		private void TryAddToStorageBoxLoad(StorageDescription description)
		{
		}

		private void Create(StorageDescription description)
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
