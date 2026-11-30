using Core.Updater;
using Game.Battle.EntityModel.Player;
using Models.Models.Damage;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerGrenadeHitMarkersUpdater : IUpdater
	{
		private readonly PlayerClientModel _clientModel;

		private readonly DamageModel _serverDamageModel;

		private long _lastDamageTickIndex;

		public PlayerGrenadeHitMarkersUpdater(PlayerClientModel clientModel, DamageModel serverDamageModel)
		{
		}

		public void Update()
		{
		}
	}
}
