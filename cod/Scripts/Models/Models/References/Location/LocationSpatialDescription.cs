using System.Numerics;
using References.Attributes;

namespace Models.References.Location
{
	[BinarySerializable]
	public class LocationSpatialDescription
	{
		public Vector3 Size { get; set; }

		public Vector3 Center { get; set; }

		public Vector3 Min { get; set; }

		public Vector3 Max { get; set; }

		public LocationSpatialDescription(Vector3 size, Vector3 center)
		{
		}
	}
}
