using Core;
using Core.Updater;
using Framework.Core.Now;

namespace Game.Battle.DeathDialog
{
	public class DeathDialogGrayScreenUpdater : IUpdater
	{
		private readonly DeathScreenView _view;

		private readonly INow _now;

		private readonly DeathScreenModel _model;

		private long _lastTime;

		private long _startBlurTime;

		public DeathDialogGrayScreenUpdater(DeathScreenView view, IRegisterDisposable registerDisposable, BattleModel battleModel)
		{
		}

		public void Update()
		{
		}

		private void LoadAndShow()
		{
		}
	}
}
