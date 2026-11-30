using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.Interact;

namespace Models.References.Plot
{
	public class ArchitectTableDescription : IEquatable<ArchitectTableDescription>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public int ModelEntityId { get; set; }

		public Vector3 Position { get; set; }

		public Quaternion Orientation { get; set; }

		public Vector3 InteractPoint { get; set; }

		public CollidersDescription Colliders { get; set; }

		public IReadOnlyList<OBB> Obbs { get; set; }

		public AABB Aabb { get; set; }

		public InteractDescription InteractDescription { get; set; }

		public ArchitectTableDescription(int ModelEntityId, Vector3 Position, Quaternion Orientation, Vector3 InteractPoint, CollidersDescription Colliders, IReadOnlyList<OBB> Obbs, AABB Aabb, InteractDescription InteractDescription)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(ArchitectTableDescription left, ArchitectTableDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ArchitectTableDescription left, ArchitectTableDescription right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(ArchitectTableDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ArchitectTableDescription([System.Runtime.CompilerServices.Nullable(1)] ArchitectTableDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int ModelEntityId, out Vector3 Position, out Quaternion Orientation, out Vector3 InteractPoint, out CollidersDescription Colliders, out IReadOnlyList<OBB> Obbs, out AABB Aabb, out InteractDescription InteractDescription)
		{
			ModelEntityId = default(int);
			Position = default(Vector3);
			Orientation = default(Quaternion);
			InteractPoint = default(Vector3);
			Colliders = null;
			Obbs = null;
			Aabb = default(AABB);
			InteractDescription = null;
		}
	}
}
