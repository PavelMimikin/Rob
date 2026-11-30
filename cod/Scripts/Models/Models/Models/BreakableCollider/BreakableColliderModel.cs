using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Physics.PhysicsBodies;
using Models.References.BreakableCollider;

namespace Models.Models.BreakableCollider
{
	public class BreakableColliderModel
	{
		private readonly IPrimitiveData<bool> _isBroken;

		[CompilerGenerated]
		private readonly LocationBreakableColliderDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsBodyId _003CBodyId_003Ek__BackingField;

		public LocationBreakableColliderDescription Description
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

		public BreakableColliderModel(LocationBreakableColliderDescription description, IPrimitiveData<bool> isBroken, PhysicsBodyId bodyId)
		{
		}
	}
}
