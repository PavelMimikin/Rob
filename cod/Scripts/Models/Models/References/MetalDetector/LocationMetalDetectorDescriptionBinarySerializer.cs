using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.MetalDetector
{
	public static class LocationMetalDetectorDescriptionBinarySerializer
	{
		public static void WriteLocationMetalDetectorDescription(this IBinaryWriteStream stream0, LocationMetalDetectorDescription value)
		{
		}

		public static bool TryReadLocationMetalDetectorDescription(this IBinaryReadStream stream0, ReadOnlyEnum<MetalDetectorDescription> MetalDetectorDescriptionEnum, out LocationMetalDetectorDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
