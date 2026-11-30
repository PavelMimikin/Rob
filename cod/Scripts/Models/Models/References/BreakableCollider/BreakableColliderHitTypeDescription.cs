using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.BreakableCollider
{
	public class BreakableColliderHitTypeDescription : EnumItem
	{
		private static readonly Enum<BreakableColliderHitTypeDescription> _enum;

		[CompilerGenerated]
		private static readonly BreakableColliderHitTypeDescription _003CShot_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BreakableColliderHitTypeDescription _003CMeleeAttack_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BreakableColliderHitTypeDescription _003CLowVelocityCollision_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BreakableColliderHitTypeDescription _003CHighVelocityCollision_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BreakableColliderHitTypeDescription _003CGrenadeDamage_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BreakableColliderHitTypeDescription _003CSimpleDotPhysicsFlyThrough_003Ek__BackingField;

		public static ReadOnlyEnum<BreakableColliderHitTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static BreakableColliderHitTypeDescription Shot
		{
			[CompilerGenerated]
			get
			{
				return _003CShot_003Ek__BackingField;
			}
		}

		public static BreakableColliderHitTypeDescription MeleeAttack
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttack_003Ek__BackingField;
			}
		}

		public static BreakableColliderHitTypeDescription LowVelocityCollision
		{
			[CompilerGenerated]
			get
			{
				return _003CLowVelocityCollision_003Ek__BackingField;
			}
		}

		public static BreakableColliderHitTypeDescription HighVelocityCollision
		{
			[CompilerGenerated]
			get
			{
				return _003CHighVelocityCollision_003Ek__BackingField;
			}
		}

		public static BreakableColliderHitTypeDescription GrenadeDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CGrenadeDamage_003Ek__BackingField;
			}
		}

		public static BreakableColliderHitTypeDescription SimpleDotPhysicsFlyThrough
		{
			[CompilerGenerated]
			get
			{
				return _003CSimpleDotPhysicsFlyThrough_003Ek__BackingField;
			}
		}

		private BreakableColliderHitTypeDescription(string id)
			: base(null, 0)
		{
		}
	}
}
