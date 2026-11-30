using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.MetalDetector
{
	public static class MetalDetectorDescriptionBinarySerializer
	{
		public static void WriteMetalDetectorDescription(this IBinaryWriteStream stream0, MetalDetectorDescription value)
		{
		}

		public static bool TryReadMetalDetectorDescription(this IBinaryReadStream stream0, ReadOnlyEnum<PhysicsMetalDetectorDescription> PhysicsMetalDetectorDescriptionEnum, out MetalDetectorDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
