using Framework.Core.BinaryStream;

namespace Models.References.KinematicObject
{
	public static class KinematicObjectDescriptionBinarySerializer
	{
		public static void WriteKinematicObjectDescription(this IBinaryWriteStream stream0, KinematicObjectDescription value)
		{
		}

		public static bool TryReadKinematicObjectDescription(this IBinaryReadStream stream0, out KinematicObjectDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
