using ClientCore.Time;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.Models.PrimitiveModel;
using Models.References.Battle;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerReceiveDamageUpdater : IUpdater
	{
		private readonly IPrimitiveModel<PlayerRoleDescription> _roleModel;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly ReceivedDamageModel _receivedDamageModel;

		private readonly TimeModel _time;

		private readonly GameObject _soundEmitter;

		private readonly BattleCharacterViewDescription _battleCharacterViewDescription;

		public PlayerReceiveDamageUpdater(IPrimitiveModel<PlayerRoleDescription> roleModel, IBattleCharacterStateModel stateModel, ReceivedDamageModel receivedDamageModel, TimeModel time, GameObject soundEmitter, BattleCharacterViewDescription battleCharacterViewDescription)
		{
		}

		public void Update()
		{
		}
	}
}
