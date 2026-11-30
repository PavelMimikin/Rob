using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.BreakableCollider;

namespace Game.Battle.LocationEffects
{
	[IsReadOnly]
	public struct LocationBreakableHit
	{
		[CompilerGenerated]
		private readonly BreakableColliderHitTypeDescription _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalDirection_003Ek__BackingField;

		public BreakableColliderHitTypeDescription Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public Vector3 LocalPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalPosition_003Ek__BackingField;
			}
		}

		public Vector3 LocalDirection
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalDirection_003Ek__BackingField;
			}
		}

		public LocationBreakableHit(BreakableColliderHitTypeDescription type, Vector3 localPosition, Vector3 localDirection)
		{
			_003CType_003Ek__BackingField = null;
			_003CLocalPosition_003Ek__BackingField = default(Vector3);
			_003CLocalDirection_003Ek__BackingField = default(Vector3);
		}
	}
}
