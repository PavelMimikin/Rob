using System.Collections.Generic;
using AK.Wwise;
using Core.Updater;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class ArmorDestroySoundUpdater : IUpdater
	{
		private readonly DamageArmorModel _damageArmorModel;

		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacterModels;

		private readonly GameObject _soundEmitter;

		private readonly Event _destroyArmor;

		private readonly Dictionary<int, long> _destroyArmorTime;

		public ArmorDestroySoundUpdater(DamageArmorModel damageArmorModel, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacterModels, GameObject soundEmitter, Event destroyArmor)
		{
		}

		public void Update()
		{
		}

		private bool HasArmor(BattleCharacterModel model)
		{
			return false;
		}

		private bool TryGetModel(int characterId, out BattleCharacterModel model)
		{
			model = null;
			return false;
		}
	}
}
