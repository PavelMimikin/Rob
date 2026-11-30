using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.Entities.KinematicObjectsController.Models;
using Game.Battle.Entities.KinematicObjectsController.Views;
using Game.Battle.Target;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.PlotSlot;
using Models.References;
using Network.Connection;

namespace Game.Battle.Entities.KinematicObjectsController.Updaters
{
	public class KinematicObjectsControllerEntityViewUpdater : IStoppedUpdater, IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly List<IStoppedUpdater> _updaters;

		private readonly KinematicObjectsControllerEntityModel _entityModel;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly IRoomConnection _battleRoomConnection;

		private readonly GlobalModel _globalModel;

		private readonly BattleScreenContent _content;

		private readonly GlobalScreenContent _globalContent;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly IRegisterDisposable _registerDisposable;

		public KinematicObjectsControllerEntityViewUpdater(KinematicObjectsControllerEntityModel entityModel, LocationScreenViewModel locationScreenViewModel, IRoomConnection battleRoomConnection, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent content, GlobalScreenContent globalContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		private void TryInit()
		{
		}

		private void RegisterZoneTarget(KinematicObjectsControllerView view, TargetObjectView targetObjectView, KinematicObjectsControllerTargetActions actions, PlotSlotModel plotSlotModel)
		{
		}

		private bool IsValidByMainBuild(int kinematicIndex, PlotSlotDescription plotSlotDescription)
		{
			return false;
		}

		private bool IsValidByCompoundWall(int kinematicIndex, PlotSlotDescription plotSlotDescription)
		{
			return false;
		}

		private KinematicObjectsControllerView GetViews(int kinematicIndex, PlotSlotDescription plotSlotDescription)
		{
			return null;
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}
	}
}
