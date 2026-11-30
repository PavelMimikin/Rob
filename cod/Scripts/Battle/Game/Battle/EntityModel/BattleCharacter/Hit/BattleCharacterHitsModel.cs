using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Weapon;

namespace Game.Battle.EntityModel.BattleCharacter.Hit
{
	[TupleElementNames(new string[] { "Position", "Normal", "Weapon", "ContactHitType", "ContactSurfaceType", "sourceId" })]
	public class BattleCharacterHitsModel : TickListDataModel<ValueTuple<Vector3, Vector3, WeaponDescription, int, byte, int>>
	{
	}
}
