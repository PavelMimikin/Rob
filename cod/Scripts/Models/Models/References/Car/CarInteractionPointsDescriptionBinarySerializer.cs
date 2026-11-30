using Framework.Core.BinaryStream;

namespace Models.References.Car
{
	public static class CarInteractionPointsDescriptionBinarySerializer
	{
		public static void WriteCarInteractionPointsDescription(this IBinaryWriteStream stream0, CarInteractionPointsDescription value)
		{
		}

		public static bool TryReadCarInteractionPointsDescription(this IBinaryReadStream stream0, out CarInteractionPointsDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
