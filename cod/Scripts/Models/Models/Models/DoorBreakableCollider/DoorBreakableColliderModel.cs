using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Physics.PhysicsBodies;
using Models.References.Door;

namespace Models.Models.DoorBreakableCollider
{
	public class DoorBreakableColliderModel
	{
		private readonly IPrimitiveData<bool> _isBroken;

		[CompilerGenerated]
		private readonly DoorBreakableColliderDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsBodyId _003CBodyId_003Ek__BackingField;

		public DoorBreakableColliderDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public PhysicsBodyId BodyId
		{
			[CompilerGenerated]
			get
			{
				return _003CBodyId_003Ek__BackingField;
			}
		}

		public bool IsBroken
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public DoorBreakableColliderModel(DoorBreakableColliderDescription description, IPrimitiveData<bool> isBroken, PhysicsBodyId bodyId)
		{
		}
	}
}
