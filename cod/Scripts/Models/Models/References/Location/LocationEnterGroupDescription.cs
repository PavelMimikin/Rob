using System.Collections.Generic;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Location
{
	[BinarySerializable]
	public class LocationEnterGroupDescription
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<LocationEnterPoint> _003CEnters_003Ek__BackingField;

		public IReadOnlyList<LocationEnterPoint> Enters
		{
			[CompilerGenerated]
			get
			{
				return _003CEnters_003Ek__BackingField;
			}
		}

		public LocationEnterGroupDescription(IReadOnlyList<LocationEnterPoint> enters)
		{
		}

		public static LocationEnterGroupDescription New(LocationEnterPoint item0, LocationEnterPoint item1, LocationEnterPoint item2)
		{
			return null;
		}

		public static LocationEnterGroupDescription New(LocationEnterPoint item0)
		{
			return null;
		}
	}
}
