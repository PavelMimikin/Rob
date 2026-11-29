using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterDamageZone;
using Models.Models.CharacterController;
using Models.Models.Knockdown;
using Models.Models.TransformModel;

namespace Models.Systems;

public class CharacterControllerImpulseVelocitySystem : System<(CharacterControllerModel character, ITransformModel transform, KnockdownModel knockdown, BattleCharacterDamageZoneModel battleCharacterDamageZone)>
{
	protected override void Tick(ITick tick)
	{
	}

	public CharacterControllerImpulseVelocitySystem()
		: base(0)
	{
	}
}
