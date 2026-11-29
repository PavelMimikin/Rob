using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.PhysicsDebug.Data.BattleCharacter;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.WorldEntities;

namespace Models.Systems;

public class CharacterControllerWaterSystem : System<(int entityId, CharacterControllerModel character)>
{
	private readonly WorldEntitiesModel _worldEntitiesModel;

	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

	private readonly IPhysicsDebugModel _physicsDebugModel;

	public CharacterControllerWaterSystem(WorldEntitiesModel worldEntitiesModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private bool TryGetWater(CharacterControllerModel character, PhysicsDebugBattleCharacterWaterTickData physicsDebug, out float waterSurfacePlaneDistance)
	{
		waterSurfacePlaneDistance = default;
		return false;
	}

	private static void WriteWaterZoneBySphereCastToDebug(PhysicsDebugBattleCharacterWaterTickData physicsDebug, CharacterControllerModel character, float waterZoneSurfacePlaneDistance)
	{
	}

	private static void WriteWaterZoneByCollisionToDebug(PhysicsDebugBattleCharacterWaterTickData physicsDebug, CharacterControllerModel character, float waterZoneSurfacePlaneDistance)
	{
	}

	private static void WriteWaterZoneResultToDebug(PhysicsDebugBattleCharacterWaterTickData physicsDebug, bool waterFound, float waterZoneSurfacePlaneDistance)
	{
	}
}
