namespace System.Reflection.Internal
{
	internal static class DecimalUtilities
	{
		public static int GetScale(this decimal value)
		{
			return 0;
		}

		public static void GetBits(this decimal value, out bool isNegative, out byte scale, out uint low, out uint mid, out uint high)
		{
			isNegative = default(bool);
			scale = default(byte);
			low = default(uint);
			mid = default(uint);
			high = default(uint);
		}
	}
}
