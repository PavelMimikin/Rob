using Framework.Core.BinaryStream;

namespace Models.References.SecurityPanel
{
	public static class SecurityPanelDescriptionBinarySerializer
	{
		public static void WriteSecurityPanelDescription(this IBinaryWriteStream stream0, SecurityPanelDescription value)
		{
		}

		public static bool TryReadSecurityPanelDescription(this IBinaryReadStream stream0, out SecurityPanelDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
