using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Location
{
	[BinarySerializable]
	public class LocationCopPointDescription : IEquatable<LocationCopPointDescription>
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

		public bool IsAvailable { get; set; }

		public Vector3 ChangeRolePoint { get; set; }

		public int CarSpawnerEntityId { get; set; }

		public int HelicopterSpawnerEntityId { get; set; }

		public IReadOnlyList<OrientedPoint> AfterDeathPoints { get; set; }

		public int EntityId { get; set; }

		public Vector3 InteractPoint { get; set; }

		public InteractDescription InteractDescription { get; set; }

		public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; set; }

		public LocationCopPointDescription(bool IsAvailable, Vector3 ChangeRolePoint, int CarSpawnerEntityId, int HelicopterSpawnerEntityId, IReadOnlyList<OrientedPoint> AfterDeathPoints, int EntityId, Vector3 InteractPoint, InteractDescription InteractDescription, HashSet<PhysicsBodyId> InteractIgnoreStaticBodies)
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
		public static bool operator !=(LocationCopPointDescription left, LocationCopPointDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationCopPointDescription left, LocationCopPointDescription right)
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
		public virtual bool Equals(LocationCopPointDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationCopPointDescription([System.Runtime.CompilerServices.Nullable(1)] LocationCopPointDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out bool IsAvailable, out Vector3 ChangeRolePoint, out int CarSpawnerEntityId, out int HelicopterSpawnerEntityId, out IReadOnlyList<OrientedPoint> AfterDeathPoints, out int EntityId, out Vector3 InteractPoint, out InteractDescription InteractDescription, out HashSet<PhysicsBodyId> InteractIgnoreStaticBodies)
		{
			IsAvailable = default(bool);
			ChangeRolePoint = default(Vector3);
			CarSpawnerEntityId = default(int);
			HelicopterSpawnerEntityId = default(int);
			AfterDeathPoints = null;
			EntityId = default(int);
			InteractPoint = default(Vector3);
			InteractDescription = null;
			InteractIgnoreStaticBodies = null;
		}
	}
}
