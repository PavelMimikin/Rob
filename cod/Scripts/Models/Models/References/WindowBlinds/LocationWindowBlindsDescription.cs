using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Interact;

namespace Models.References.WindowBlinds
{
	public class LocationWindowBlindsDescription : IEquatable<LocationWindowBlindsDescription>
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

		public Vector3 InteractPoint { get; set; }

		public InteractDescription InteractDescription { get; set; }

		public LocationWindowBlindsDescription(int EntityId, Vector3 InteractPoint, InteractDescription InteractDescription)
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
		public static bool operator !=(LocationWindowBlindsDescription left, LocationWindowBlindsDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationWindowBlindsDescription left, LocationWindowBlindsDescription right)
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
		public virtual bool Equals(LocationWindowBlindsDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationWindowBlindsDescription([System.Runtime.CompilerServices.Nullable(1)] LocationWindowBlindsDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out Vector3 InteractPoint, out InteractDescription InteractDescription)
		{
			EntityId = default(int);
			InteractPoint = default(Vector3);
			InteractDescription = null;
		}
	}
}
