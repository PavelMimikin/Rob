using ClientCore.Time;
using Core.Updater;
using Game.Battle.Ui;
using Models.Models.Health;

namespace Game.Battle.EntityModel.Player
{
	public class ReceiveDamageViewUpdater : IUpdater
	{
		private readonly ReceivedDamageModel _receivedDamageModel;

		private readonly VignetteView _vignetteView;

		private readonly TimeModel _time;

		private readonly HealthModel _health;

		private bool _isDeath;

		public ReceiveDamageViewUpdater(ReceivedDamageModel receivedDamageModel, VignetteView vignetteView, TimeModel time, HealthModel health)
		{
		}

		public void Update()
		{
		}
	}
}
