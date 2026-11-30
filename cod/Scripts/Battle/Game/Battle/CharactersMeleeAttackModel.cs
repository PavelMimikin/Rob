using System;
using System.Runtime.CompilerServices;
using Game.Battle.EntityModel.BattleCharacter.Hit;
using UnityEngine;

namespace Game.Battle
{
	[TupleElementNames(new string[] { "origin", "direction" })]
	public class CharactersMeleeAttackModel : TickListDataModel<ValueTuple<Vector3, Vector3>>
	{
	}
}
