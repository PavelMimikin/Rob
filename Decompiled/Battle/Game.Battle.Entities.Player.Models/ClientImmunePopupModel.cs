using System.Collections.Generic;
using Models.Models.BattleCharacter;
using UnityEngine;

namespace Game.Battle.Entities.Player.Models;

public class ClientImmunePopupModel
{
	public enum DamageType : byte
	{
		Shot,
		Grenade,
		Melee
	}

	private readonly Dictionary<BattleCharacterModel, (Vector3 Position, DamageType Type)> _dictionary;

	public void Add(BattleCharacterModel model, Vector3 position, DamageType damageType)
	{
	}

	public void Clear()
	{
	}

	public Dictionary<BattleCharacterModel, (Vector3, DamageType)>.Enumerator GetEnumerator()
	{
		return default;
	}
}
