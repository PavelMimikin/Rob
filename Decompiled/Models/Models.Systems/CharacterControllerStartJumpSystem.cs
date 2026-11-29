using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterDamageZone;
using Models.Models.CharacterController;
using Models.Models.EventModel;
using Models.Models.PhysicsScene;
using Models.Models.SphereCast;
using Models.References.Character;

namespace Models.Systems;

public class CharacterControllerStartJumpSystem : System<(CharacterControllerModel character, IEventModel jumpInput, BattleCharacterDamageZoneModel battleCharacterDamageZone)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	private readonly SphereCastModel _sphereCastModel;

	private const float _eps = 1E-05f;

	private const float _castRadiusEps = 0.01f;

	public CharacterControllerStartJumpSystem(PhysicsSceneModel physicsSceneModel, SphereCastModel sphereCastModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private bool IsFreeSpaceAbove(CharacterControllerModel character)
	{
		return false;
	}

	private (float, float, float) CalculateCastParams(PhysicsCharacterConfig config, float capsuleLength, float capsuleRadius)
	{
		return default;
	}

	private bool IsJumpBlockedByDamageZone(BattleCharacterDamageZoneModel battleCharacterDamageZone)
	{
		return false;
	}

	private void ClearEvents(CharacterControllerModel character)
	{
	}
}
