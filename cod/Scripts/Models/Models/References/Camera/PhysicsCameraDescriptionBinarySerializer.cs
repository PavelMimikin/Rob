using Framework.Core.BinaryStream;

namespace Models.References.Camera
{
	public static class PhysicsCameraDescriptionBinarySerializer
	{
		public static void WritePhysicsCameraDescription(this IBinaryWriteStream stream0, PhysicsCameraDescription value)
		{
		}

		public static bool TryReadPhysicsCameraDescription(this IBinaryReadStream stream0, out PhysicsCameraDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
