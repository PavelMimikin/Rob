using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Interact;

namespace Models.References.Door
{
	public class LocationBuilderDoorDescription : IEquatable<LocationBuilderDoorDescription>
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

		public LocationDoorBaseDescription BaseDescription { get; set; }

		public InteractDescription InteractDescription { get; set; }

		public LocationBuilderDoorDescription(LocationDoorBaseDescription BaseDescription, InteractDescription InteractDescription)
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
		public static bool operator !=(LocationBuilderDoorDescription left, LocationBuilderDoorDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationBuilderDoorDescription left, LocationBuilderDoorDescription right)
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
		public virtual bool Equals(LocationBuilderDoorDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationBuilderDoorDescription([System.Runtime.CompilerServices.Nullable(1)] LocationBuilderDoorDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LocationDoorBaseDescription BaseDescription, out InteractDescription InteractDescription)
		{
			BaseDescription = null;
			InteractDescription = null;
		}
	}
}
