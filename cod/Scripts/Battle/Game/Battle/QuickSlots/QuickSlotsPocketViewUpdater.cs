using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inventory;
using Game.Common;
using Models.Models.BattleCharacter;

namespace Game.Battle.QuickSlots
{
	public class QuickSlotsPocketViewUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public QuickSlotsPocketViewUpdater(BattleModel battleModel, IReadOnlyList<ItemQuickSlotPocketView> stackableSlotViews, PlayerClientModel clientModel, BattleCharacterModel serverModel, UpdaterPool updaterPool, GlobalScreenContent globalScreenContent, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
