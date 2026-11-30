using Framework.Core.BinaryStream;

namespace Models.References.Container
{
	public static class ContainerTypeDescriptionBinarySerializer
	{
		public static void WriteContainerTypeDescription(this IBinaryWriteStream stream0, ContainerTypeDescription value)
		{
		}

		public static bool TryReadContainerTypeDescription(this IBinaryReadStream stream0, out ContainerTypeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
