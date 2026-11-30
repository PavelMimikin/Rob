using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Door;
using Game.Common;
using Models.Models.Door;

namespace Game.Battle.Entities.Door.Updaters
{
	public class DoorEntityViewUpdater : IStoppedUpdater, IUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		public DoorEntityViewUpdater(DoorModel doorModel, DoorEntityView doorEntityView, BattleModel battleModel, DoorViewDescription doorViewDescription, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}
	}
}
