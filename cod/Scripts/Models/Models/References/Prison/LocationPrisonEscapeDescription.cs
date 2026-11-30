using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Prison
{
	[BinarySerializable]
	public class LocationPrisonEscapeDescription : IEquatable<LocationPrisonEscapeDescription>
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

		public int Index { get; set; }

		public int EntityId { get; set; }

		public Vector3 InteractPoint { get; set; }

		public InteractDescription InteractDescription { get; set; }

		public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; set; }

		public LocationPrisonEscapeDescription(int Index, int EntityId, Vector3 InteractPoint, InteractDescription InteractDescription, HashSet<PhysicsBodyId> InteractIgnoreStaticBodies)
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
		public static bool operator !=(LocationPrisonEscapeDescription left, LocationPrisonEscapeDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationPrisonEscapeDescription left, LocationPrisonEscapeDescription right)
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
		public virtual bool Equals(LocationPrisonEscapeDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationPrisonEscapeDescription([System.Runtime.CompilerServices.Nullable(1)] LocationPrisonEscapeDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int Index, out int EntityId, out Vector3 InteractPoint, out InteractDescription InteractDescription, out HashSet<PhysicsBodyId> InteractIgnoreStaticBodies)
		{
			Index = default(int);
			EntityId = default(int);
			InteractPoint = default(Vector3);
			InteractDescription = null;
			InteractIgnoreStaticBodies = null;
		}
	}
}
