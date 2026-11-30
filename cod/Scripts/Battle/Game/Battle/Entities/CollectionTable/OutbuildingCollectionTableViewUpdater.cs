using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Collections;
using Game.Battle.EntityModel.CollectionTable;
using Game.Global;
using Game.Targets;
using Models.Models.CrouchStandUp;
using Models.Models.Outbuilding;
using Models.Models.Plot;
using Models.References.Builder;
using Models.References.Collection;
using Utils.RenderersCullingSystem;

namespace Game.Battle.Entities.CollectionTable
{
	public class OutbuildingCollectionTableViewUpdater : IUpdater
	{
		private readonly OutbuildingModel _outbuildingModel;

		private readonly OutbuildingSlotDescription _outbuildingSlotDescription;

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly bool _firstLookPresentation;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly PlotModel _plotModel;

		private readonly UpdaterPool _updaterPool;

		private readonly ReadOnly.Dictionary<int, RenderersCullingRoomModel> _buildingRooms;

		private readonly int _roomId;

		private IUpdater _updater;

		private IStoppedUpdater _roomUpdater;

		private IUpdater _firstLookUpdater;

		private IRegisterDisposable _registerDisposable;

		private CollectionTableDescription _description;

		private CollectionTableView _view;

		private bool _isContentLoading;

		private bool _isContentCreated;

		public OutbuildingCollectionTableViewUpdater(PlotModel plotModel, OutbuildingSlotDescription outbuildingSlotDescription, IRegisterDisposable outbuildingRegisterDisposable, GlobalModel globalModel, BattleModel battleModel, CrouchStandUpModel crouchStandUpModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, ReadOnly.Dictionary<int, RenderersCullingRoomModel> buildingRooms, int roomId, bool firstLookPresentation, UpdaterPool updaterPool)
		{
		}

		public void Update()
		{
		}

		private bool IsContentLoaded(CollectionTableDescription description)
		{
			return false;
		}

		private void TryAddToCollectionTableLoad(CollectionTableDescription description)
		{
		}

		private void Create(CollectionTableDescription description)
		{
		}

		private void Dispose()
		{
		}
	}
}
