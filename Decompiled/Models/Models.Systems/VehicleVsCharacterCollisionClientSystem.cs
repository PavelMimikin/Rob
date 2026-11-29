using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.PhysicsScene;
using Models.Models.Vehicle;
using Models.Physics.Collections.Data;
using Models.Physics.Utils.SpecialCollisionsData;
using Models.References.Location;

namespace Models.Systems;

public class VehicleVsCharacterCollisionClientSystem : VehicleVsCharacterCollisionSystem
{
	public VehicleVsCharacterCollisionClientSystem(PhysicsSceneModel physicsSceneModel, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters, LocationDescription location, PhysicsLinkedListData<VehicleVsCharacterSpecialCollisionData> vehicleVsCharacterSpecialCollisions)
		: base(null, null, null, null)
	{
	}

	protected override void ApplyKnockdown(long now, BattleCharacterModel battleCharacter, VehicleModel vehicle, in Vector3 vehiclePosition, in Quaternion vehicleOrientation)
	{
	}
}
