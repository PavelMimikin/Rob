using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterDamageZone;
using Models.Models.CharacterController;
using Models.References.DamageZone;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "character", "battleCharacterDamageZone" })]
	public class CharacterControllerAirTriggersSystem : System<ValueTuple<CharacterControllerModel, BattleCharacterDamageZoneModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		private static bool ShouldUpdateAirVelocity(BattleCharacterDamageZoneModel battleCharacterDamageZone)
		{
			return false;
		}

		private static bool IsDamageZoneEffectWithVelocityModifier(DamageZoneEffectDescription damageZoneEffect)
		{
			return false;
		}

		public CharacterControllerAirTriggersSystem()
			: base(0)
		{
		}
	}
}
