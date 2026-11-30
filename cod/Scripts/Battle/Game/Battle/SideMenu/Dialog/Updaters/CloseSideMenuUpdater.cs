using System.Collections.Generic;
using Core.Updater;
using Game.Global;
using Game.Shared.Models.Screens;

namespace Game.Battle.SideMenu.Dialog.Updaters
{
	public class CloseSideMenuUpdater : IUpdater
	{
		private readonly IScreenModel _sideMenuScreenModel;

		private bool _isAnotherDialogActive;

		private readonly List<IScreenModel> _dialogs;

		public CloseSideMenuUpdater(BattleModel battleModel, GlobalModel globalModel)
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
