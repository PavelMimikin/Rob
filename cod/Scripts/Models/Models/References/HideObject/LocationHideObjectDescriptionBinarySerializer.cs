using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.HideObject
{
	public static class LocationHideObjectDescriptionBinarySerializer
	{
		public static void WriteLocationHideObjectDescription(this IBinaryWriteStream stream0, LocationHideObjectDescription value)
		{
		}

		public static bool TryReadLocationHideObjectDescription(this IBinaryReadStream stream0, ReadOnlyEnum<HideObjectDescription> HideObjectDescriptionEnum, out LocationHideObjectDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
