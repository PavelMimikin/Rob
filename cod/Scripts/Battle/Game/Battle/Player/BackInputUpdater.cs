using Core.Updater;
using Game.Battle.Inputs;
using Game.Shared.Models.Screens;

namespace Game.Battle.Player
{
	public class BackInputUpdater : IUpdater
	{
		private readonly IScreenModel _sideMenuDialog;

		private readonly InputModel _backInputModel;

		public BackInputUpdater(IScreenModel sideMenuDialog, InputModel backInputModel)
		{
		}

		public void Update()
		{
		}
	}
}
