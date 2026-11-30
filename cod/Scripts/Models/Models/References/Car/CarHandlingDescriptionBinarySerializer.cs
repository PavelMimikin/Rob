using Framework.Core.BinaryStream;

namespace Models.References.Car
{
	public static class CarHandlingDescriptionBinarySerializer
	{
		public static void WriteCarHandlingDescription(this IBinaryWriteStream stream0, CarHandlingDescription value)
		{
		}

		public static bool TryReadCarHandlingDescription(this IBinaryReadStream stream0, out CarHandlingDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
