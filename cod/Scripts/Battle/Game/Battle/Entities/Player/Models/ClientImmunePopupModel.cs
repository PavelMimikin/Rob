using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Models.BattleCharacter;
using UnityEngine;

namespace Game.Battle.Entities.Player.Models
{
	public class ClientImmunePopupModel
	{
		public enum DamageType : byte
		{
			Shot = 0,
			Grenade = 1,
			Melee = 2
		}

		[TupleElementNames(new string[] { "Position", "Type" })]
		private readonly Dictionary<BattleCharacterModel, ValueTuple<Vector3, DamageType>> _dictionary;

		public void Add(BattleCharacterModel model, Vector3 position, DamageType damageType)
		{
		}

		public void Clear()
		{
		}

		public Dictionary<BattleCharacterModel, ValueTuple<Vector3, DamageType>>.Enumerator GetEnumerator()
		{
			return default(Dictionary<BattleCharacterModel, ValueTuple<Vector3, DamageType>>.Enumerator);
		}
	}
}
