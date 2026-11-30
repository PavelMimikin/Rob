using Core.Updater;
using Game.Global;

namespace Game.Battle.DeathDialog
{
	public class HideHomeButtonsOnEvictUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly DeathScreenModel _model;

		private readonly bool _wasSelfSettlement;

		private bool _hadAddress;

		public HideHomeButtonsOnEvictUpdater(GlobalModel globalModel, DeathScreenModel model)
		{
		}

		public void Update()
		{
		}

		private bool ShouldShowButton(ReviveButtonModel button)
		{
			return false;
		}
	}
}
