using Core.Updater;
using Game.Battle.Ui;
using Models.Models.Health;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerHealthVignetteUpdater : IUpdater
	{
		private readonly HealthModel _health;

		private readonly VignetteBloodView _vignetteView;

		private int _oldHp;

		private bool _isDeath;

		public PlayerHealthVignetteUpdater(HealthModel health, VignetteBloodView vignetteView)
		{
		}

		public void Update()
		{
		}
	}
}
