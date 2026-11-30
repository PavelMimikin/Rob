using Framework.Core.BinaryStream;

namespace Models.References.HideObject
{
	public static class HideObjectDescriptionBinarySerializer
	{
		public static void WriteHideObjectDescription(this IBinaryWriteStream stream0, HideObjectDescription value)
		{
		}

		public static bool TryReadHideObjectDescription(this IBinaryReadStream stream0, out HideObjectDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
