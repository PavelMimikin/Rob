using Framework.Core.BinaryStream;

namespace Models.References.Colliders
{
	public static class BoxColliderDescriptionBinarySerializer
	{
		public static void WriteBoxColliderDescription(this IBinaryWriteStream stream0, BoxColliderDescription value)
		{
		}

		public static bool TryReadBoxColliderDescription(this IBinaryReadStream stream0, out BoxColliderDescription value0)
		{
			value0 = default(BoxColliderDescription);
			return false;
		}
	}
}
