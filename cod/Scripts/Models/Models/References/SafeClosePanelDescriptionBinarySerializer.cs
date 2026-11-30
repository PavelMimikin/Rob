using Framework.Core.BinaryStream;

namespace Models.References
{
	public static class SafeClosePanelDescriptionBinarySerializer
	{
		public static void WriteSafeClosePanelDescription(this IBinaryWriteStream stream0, SafeClosePanelDescription value)
		{
		}

		public static bool TryReadSafeClosePanelDescription(this IBinaryReadStream stream0, out SafeClosePanelDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
