using System.Runtime.CompilerServices;
using Models.Physics.Collections.Data;
using Models.Physics.Utils.SpecialCollisionsData;

namespace Models.Models.SpecialCollisions
{
	public class SpecialCollisionsModel
	{
		[CompilerGenerated]
		private readonly PhysicsLinkedListData<CarVsCarSpecialCollisionData> _003CCarVsCarCollisionsData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsLinkedListData<VehicleVsCharacterSpecialCollisionData> _003CVehicleVsCharacterCollisionsData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsLinkedListData<VehicleVsBreakableColliderSpecialCollisionData> _003CVehicleVsBreakableColliderCollisionsData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsLinkedListData<VehicleVsDoorSpecialCollisionData> _003CVehicleVsDoorCollisionsData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsLinkedListData<KinematicVsCharacterSpecialCollisionData> _003CKinematicVsCharacterCollisionData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsLinkedListData<KinematicVsVehicleSpecialCollisionData> _003CKinematicVsVehicleCollisionData_003Ek__BackingField;

		public PhysicsLinkedListData<CarVsCarSpecialCollisionData> CarVsCarCollisionsData
		{
			[CompilerGenerated]
			get
			{
				return _003CCarVsCarCollisionsData_003Ek__BackingField;
			}
		}

		public PhysicsLinkedListData<VehicleVsCharacterSpecialCollisionData> VehicleVsCharacterCollisionsData
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleVsCharacterCollisionsData_003Ek__BackingField;
			}
		}

		public PhysicsLinkedListData<VehicleVsBreakableColliderSpecialCollisionData> VehicleVsBreakableColliderCollisionsData
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleVsBreakableColliderCollisionsData_003Ek__BackingField;
			}
		}

		public PhysicsLinkedListData<VehicleVsDoorSpecialCollisionData> VehicleVsDoorCollisionsData
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleVsDoorCollisionsData_003Ek__BackingField;
			}
		}

		public PhysicsLinkedListData<KinematicVsCharacterSpecialCollisionData> KinematicVsCharacterCollisionData
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicVsCharacterCollisionData_003Ek__BackingField;
			}
		}

		public PhysicsLinkedListData<KinematicVsVehicleSpecialCollisionData> KinematicVsVehicleCollisionData
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicVsVehicleCollisionData_003Ek__BackingField;
			}
		}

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
}
