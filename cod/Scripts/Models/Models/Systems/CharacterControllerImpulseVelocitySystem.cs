using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterDamageZone;
using Models.Models.CharacterController;
using Models.Models.Knockdown;
using Models.Models.TransformModel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "character", "transform", "knockdown", "battleCharacterDamageZone" })]
	public class CharacterControllerImpulseVelocitySystem : System<ValueTuple<CharacterControllerModel, ITransformModel, KnockdownModel, BattleCharacterDamageZoneModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public CharacterControllerImpulseVelocitySystem()
			: base(0)
		{
		}
	}
}
