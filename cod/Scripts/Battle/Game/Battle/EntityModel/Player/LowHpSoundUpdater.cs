using AK.Wwise;
using Core.Updater;
using Models.Models.Health;
using Models.Models.Knockout;

namespace Game.Battle.EntityModel.Player
{
	public class LowHpSoundUpdater : IUpdater
	{
		private readonly HealthModel _health;

		private readonly KnockoutModel _knockoutModel;

		private readonly RTPC _playerHp;

		private int _healthAmount;

		public LowHpSoundUpdater(HealthModel health, KnockoutModel knockoutModel, RTPC playerHp)
		{
		}

		public void Update()
		{
		}
	}
}
