using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.References.Door
{
	public class LocationDoorBaseDescription : IEquatable<LocationDoorBaseDescription>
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

		public int EntityId { get; set; }

		public DoorDescription DoorDescription { get; set; }

		public Vector3 InteractPoint { get; set; }

		public Vector3 WorldPosition { get; set; }

		public Quaternion WorldOrientation { get; set; }

		public DoorOpenDirection OpenDirection { get; set; }

		public LocationDoorBaseDescription(int EntityId, DoorDescription DoorDescription, Vector3 InteractPoint, Vector3 WorldPosition, Quaternion WorldOrientation, DoorOpenDirection OpenDirection)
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
		public static bool operator !=(LocationDoorBaseDescription left, LocationDoorBaseDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationDoorBaseDescription left, LocationDoorBaseDescription right)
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
		public virtual bool Equals(LocationDoorBaseDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationDoorBaseDescription([System.Runtime.CompilerServices.Nullable(1)] LocationDoorBaseDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out DoorDescription DoorDescription, out Vector3 InteractPoint, out Vector3 WorldPosition, out Quaternion WorldOrientation, out DoorOpenDirection OpenDirection)
		{
			EntityId = default(int);
			DoorDescription = null;
			InteractPoint = default(Vector3);
			WorldPosition = default(Vector3);
			WorldOrientation = default(Quaternion);
			OpenDirection = default(DoorOpenDirection);
		}
	}
}
