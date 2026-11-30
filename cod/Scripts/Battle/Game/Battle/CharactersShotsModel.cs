using System;
using System.Runtime.CompilerServices;
using Game.Battle.EntityModel.BattleCharacter.Hit;
using Models.References.Weapon;
using UnityEngine;

namespace Game.Battle
{
	[TupleElementNames(new string[] { "startPos", "direction", "endPosition", "weaponDescription" })]
	public class CharactersShotsModel : TickListDataModel<ValueTuple<Vector3, Vector3, Vector3, WeaponDescription>>
	{
	}
}
