using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Door
{
	[BinarySerializable]
	public class DoorPartDescription
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<DoorColliderDescription> _003CColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<DoorBreakableColliderDescription>> _003CBreakableCollidersCollection_003Ek__BackingField;

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public IReadOnlyList<DoorColliderDescription> Colliders
		{
			[CompilerGenerated]
			get
			{
				return _003CColliders_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<DoorBreakableColliderDescription>> BreakableCollidersCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableCollidersCollection_003Ek__BackingField;
			}
		}

		public IReadOnlyList<DoorBreakableColliderDescription> BreakableColliders
		{
			get
			{
				return null;
			}
		}

		public DoorPartDescription(Vector3 position, IReadOnlyList<DoorColliderDescription> colliders, Lazy<IReadOnlyList<DoorBreakableColliderDescription>> breakableCollidersCollection)
		{
		}
	}
}
