namespace Game.Global.Analytics.Tpm
{
	public static class TpmInfoFormat
	{
		private const uint TpmVersion12 = 1u;

		private const uint TpmVersion20 = 2u;

		private const int FirmwareVersionInfoSize = 8;

		private const int ManufacturerIdSize = 4;

		private const int MaxManufacturerIdLength = 8;

		private const byte FirstPrintableAscii = 33;

		private const byte LastPrintableAscii = 126;

		private const byte Space = 32;

		public static string ToSpecVersion(uint? tpmVersion)
		{
			return null;
		}

		public static string ToManufacturerId(uint value)
		{
			return null;
		}

		public static string ToManufacturerId(byte[] utf16NullTerminated)
		{
			return null;
		}

		private static string ToPrintableAscii(byte[] bytes, int length)
		{
			return null;
		}

		public static string ToFirmwareVersion(byte[] firmwareVersionInfo)
		{
			return null;
		}
	}
}
