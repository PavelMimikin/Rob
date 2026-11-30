using Core.Updater;
using Game.Shared.Models.Screens;
using Models.Models.VigilantNpc;

namespace Game.Battle.Laptop
{
	public class ResetDialogByVigilantNpcUpdater : IUpdater
	{
		private readonly VigilantNpcModel _vigilantNpcModel;

		private readonly ScreenModel _dialogModel;

		public ResetDialogByVigilantNpcUpdater(VigilantNpcModel vigilantNpcModel, ScreenModel dialogModel)
		{
		}

		public void Update()
		{
		}
	}
}
