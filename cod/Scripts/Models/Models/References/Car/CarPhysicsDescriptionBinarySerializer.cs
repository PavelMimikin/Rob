using Framework.Core.BinaryStream;

namespace Models.References.Car
{
	public static class CarPhysicsDescriptionBinarySerializer
	{
		public static void WriteCarPhysicsDescription(this IBinaryWriteStream stream0, CarPhysicsDescription value)
		{
		}

		public static bool TryReadCarPhysicsDescription(this IBinaryReadStream stream0, out CarPhysicsDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
