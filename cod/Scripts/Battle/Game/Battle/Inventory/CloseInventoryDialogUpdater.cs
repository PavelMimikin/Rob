using System.Collections.Generic;
using Core.Updater;
using Game.Global;
using Game.Shared.Models.Screens;

namespace Game.Battle.Inventory
{
	public class CloseInventoryDialogUpdater : IUpdater
	{
		private readonly IScreenModel _inventoryDialogModel;

		private readonly List<IScreenModel> _dialogs;

		private bool _isAnotherDialogActive;

		public CloseInventoryDialogUpdater(BattleModel battleModel, GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}

		private bool IsAnotherDialogActive()
		{
			return false;
		}
	}
}
