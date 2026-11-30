using System.Collections.Generic;
using ClientCore.Utils;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Plot.Builder;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.CrouchStandUp;
using Models.Models.InteractRaycast;
using Models.Models.Outbuilding;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Plot;
using Models.Models.PlotSlot;
using Models.Models.PrimitiveModel;
using Models.Models.WorldEntities;
using Models.References.Builder;
using Network.Connection;

namespace Game.Battle.EntityModel.Plot.Builder.Outbuilding
{
	public class OutbuildingViewUpdater : IUpdater
	{
		private readonly IPrimitiveModel<OutbuildingDescription> _outbuildingSlotModel;

		private readonly OutbuildingModel _outbuildingModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly PlotModel _plotModel;

		private readonly OutbuildingSlotDescription _outbuildingSlotDescription;

		private readonly BattleModel _battleModel;

		private readonly Dictionary<int, IClientUpdater> _plotColliderUpdaters;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly GlobalModel _globalModel;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly IRoomConnection _battleRoomConnection;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly InputActions _inputActions;

		private readonly PlotSlotModel _plotSlotModel;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly InteractRaycastModel _interactRaycastModel;

		private readonly UpdaterPool _updaterPool;

		private OutbuildingDescription _description;

		private LocationPlotOutbuildingViewModel _viewModel;

		private IRegisterDisposable _viewModelRegisterDisposable;

		private IRegisterDisposable _registerDisposable;

		private CompositeUpdater _updater;

		public OutbuildingViewUpdater(PlotModel plotModel, OutbuildingSlotDescription outbuildingSlotDescription, BattleModel battleModel, IRegisterDisposable registerDisposable, Dictionary<int, IClientUpdater> plotColliderUpdaters, PhysicsSceneModel physicsSceneModel, ITargetSubsystem targetSubsystem, GlobalModel globalModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, IRoomConnection battleRoomConnection, GlobalScreenContent globalScreenContent, InputActions inputActions, CrouchStandUpModel crouchStandUpModel, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool)
		{
		}

		public void Update()
		{
		}

		private bool TryCreate()
		{
			return false;
		}

		private void CreateOutbuilding(PlotOutbuildingView view)
		{
		}

		private bool TryShowOutbuildingPresentation(bool isPlayerOwner)
		{
			return false;
		}

		private void Dispose()
		{
		}
	}
}
