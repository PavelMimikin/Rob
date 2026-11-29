using System.Collections.Generic;
using References.Attributes;

namespace Models.References.Location;

[BinarySerializable]
public class LocationEnterGroupDescription
{
	public IReadOnlyList<LocationEnterPoint> Enters { get; }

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
