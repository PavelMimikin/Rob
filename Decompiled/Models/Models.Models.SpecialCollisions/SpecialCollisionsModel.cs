using Models.Physics.Collections.Data;
using Models.Physics.Utils.SpecialCollisionsData;

namespace Models.Models.SpecialCollisions;

public class SpecialCollisionsModel
{
	public PhysicsLinkedListData<CarVsCarSpecialCollisionData> CarVsCarCollisionsData { get; }

	public PhysicsLinkedListData<VehicleVsCharacterSpecialCollisionData> VehicleVsCharacterCollisionsData { get; }

	public PhysicsLinkedListData<VehicleVsBreakableColliderSpecialCollisionData> VehicleVsBreakableColliderCollisionsData { get; }

	public PhysicsLinkedListData<VehicleVsDoorSpecialCollisionData> VehicleVsDoorCollisionsData { get; }

	public PhysicsLinkedListData<KinematicVsCharacterSpecialCollisionData> KinematicVsCharacterCollisionData { get; }

	public PhysicsLinkedListData<KinematicVsVehicleSpecialCollisionData> KinematicVsVehicleCollisionData { get; }

	public SpecialCollisionsModel(int capacity = 16)
	{
	}

	public ref CarVsCarSpecialCollisionData RegisterCarVsCarCollision()
	{
		throw null;
	}

	public ref VehicleVsCharacterSpecialCollisionData RegisterVehicleVsCharacterCollision()
	{
		throw null;
	}

	public ref VehicleVsBreakableColliderSpecialCollisionData RegisterVehicleVsBreakableColliderCollision()
	{
		throw null;
	}

	public ref VehicleVsDoorSpecialCollisionData RegisterVehicleVsDoorCollision()
	{
		throw null;
	}

	public ref KinematicVsCharacterSpecialCollisionData RegisterKinematicVsCharacterCollision()
	{
		throw null;
	}

	public ref KinematicVsVehicleSpecialCollisionData RegisterKinematicVsVehicleCollision()
	{
		throw null;
	}

	public void ClearAllRegisteredCollisions()
	{
	}
}
