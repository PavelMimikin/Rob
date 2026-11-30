using Framework.Core.BinaryStream;

namespace Models.References.Car
{
	public static class CarSteeringDescriptionBinarySerializer
	{
		public static void WriteCarSteeringDescription(this IBinaryWriteStream stream0, CarSteeringDescription value)
		{
		}

		public static bool TryReadCarSteeringDescription(this IBinaryReadStream stream0, out CarSteeringDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
