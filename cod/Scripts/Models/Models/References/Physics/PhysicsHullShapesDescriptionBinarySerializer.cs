using Framework.Core.BinaryStream;

namespace Models.References.Physics
{
	public static class PhysicsHullShapesDescriptionBinarySerializer
	{
		public static void WritePhysicsHullShapesDescription(this IBinaryWriteStream stream0, PhysicsHullShapesDescription value)
		{
		}

		public static bool TryReadPhysicsHullShapesDescription(this IBinaryReadStream stream0, out PhysicsHullShapesDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
