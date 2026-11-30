using Core.Updater;
using Framework.Core.Now;

namespace Game.Battle.DeathDialog
{
	public class DeathDialogBlurUpdater : IUpdater
	{
		private readonly DeathScreenView _view;

		private readonly INow _now;

		private readonly DeathScreenModel _model;

		private long _startBlurTime;

		public DeathDialogBlurUpdater(DeathScreenView view, BattleModel battleModel)
		{
		}

		public void Update()
		{
		}
	}
}
