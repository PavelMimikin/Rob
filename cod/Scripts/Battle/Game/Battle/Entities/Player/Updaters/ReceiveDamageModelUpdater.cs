using ClientCore.Time;
using Core.Updater;
using Framework.Replication.Data.Primitive;
using Game.Battle.EntityModel.Player;
using Game.Global;
using Models.Models.Armor;
using Models.Models.BattleCharacter;
using Models.Models.CharacterImmuneState;
using Models.Models.Health;
using Models.Models.Hits;
using Models.Models.Knockout;

namespace Game.Battle.Entities.Player.Updaters
{
	public class ReceiveDamageModelUpdater : IUpdater
	{
		private readonly HealthModel _health;

		private readonly ReceivedDamageModel _receivedDamageModel;

		private readonly DisconnectInfoModel _disconnectInfoModel;

		private readonly TimeModel _time;

		private readonly ArmorModel _armor;

		private readonly HitsModel _hitsModel;

		private readonly IPrimitiveData<long> _nonLethalHitTs;

		private readonly KnockoutModel _knockout;

		private readonly CharacterImmuneStateModel _immuneModel;

		private int _oldHealth;

		private int _oldArmor;

		private long _lastTs;

		private long _lastNonLethalHitTs;

		private bool _isKnockout;

		public ReceiveDamageModelUpdater(BattleCharacterModel model, ReceivedDamageModel receivedDamageModel, DisconnectInfoModel disconnectInfoModel, TimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}
