using System;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References.Location
{
	[BinarySerializable]
	public class LocationEnterPoint : IEquatable<LocationEnterPoint>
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

		public OrientedPoint Ground { get; set; }

		public OrientedPoint Helicopter { get; set; }

		public LocationEnterPoint(OrientedPoint Ground, OrientedPoint Helicopter)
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
		public static bool operator !=(LocationEnterPoint left, LocationEnterPoint right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationEnterPoint left, LocationEnterPoint right)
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
		public virtual bool Equals(LocationEnterPoint other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationEnterPoint([System.Runtime.CompilerServices.Nullable(1)] LocationEnterPoint original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OrientedPoint Ground, out OrientedPoint Helicopter)
		{
			Ground = null;
			Helicopter = null;
		}
	}
}
