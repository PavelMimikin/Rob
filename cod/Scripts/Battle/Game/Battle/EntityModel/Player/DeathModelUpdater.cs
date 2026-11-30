using ClientCore.CharacterSlotsModel;
using Core.Updater;
using Framework.Core.Collections;
using Game.Global;
using Game.Global.Codex.Models;
using Models.Models.BattleCharacter;
using Models.Models.Health;

namespace Game.Battle.EntityModel.Player
{
	public class DeathModelUpdater : IUpdater
	{
		private readonly BattleCharacterModel _model;

		private readonly ClientCodexModel _codexModel;

		private readonly ClientCharacterSlotsModel _characterSlotsModel;

		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacterModels;

		private readonly HealthModel _healthModel;

		private bool _isDead;

		public DeathModelUpdater(PlayerEntityModel player, GlobalModel globalModel, ClientCharacterSlotsModel characterSlotsModel, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacterModels, HealthModel healthModel)
		{
		}

		public void Update()
		{
		}
	}
}
