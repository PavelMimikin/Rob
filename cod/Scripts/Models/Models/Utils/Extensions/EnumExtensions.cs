using System;

namespace Models.Utils.Extensions
{
	public static class EnumExtensions
	{
		public static byte CalculateEnumMaxValue<T>() where T : Enum
		{
			return 0;
		}

		public static byte CalculateFlagsEnumMaxValue<T>() where T : Enum
		{
			return 0;
		}
	}
}
