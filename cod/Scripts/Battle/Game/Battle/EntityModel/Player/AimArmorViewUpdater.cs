using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Framework.Core.Collections;
using Game.Battle.Entities.Player.Models;
using Game.Battle.Entities.Player.Updaters;
using Inputs;
using Models.Models.BattleCharacter;
using Models.Models.Health;

namespace Game.Battle.EntityModel.Player
{
	public class AimArmorViewUpdater : IUpdater
	{
		private readonly DamageArmorModel _damageArmorModel;

		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacterModels;

		private readonly AimPointerIconView _aimPointerIconView;

		private readonly HealthModel _health;

		private readonly KillOtherCharacterModel _killOtherCharacter;

		[TupleElementNames(new string[] { "id", "ts" })]
		private ValueTuple<int, long> _oldAnim;

		public AimArmorViewUpdater(DamageArmorModel damageArmorModel, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacterModels, AimPointerIconView aimPointerIconView, HealthModel health, KillOtherCharacterModel killOtherCharacter, DeviceModel deviceModel)
		{
		}

		public void Update()
		{
		}
	}
}
