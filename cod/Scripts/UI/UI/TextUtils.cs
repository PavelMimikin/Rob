using System.Globalization;
using UnityEngine.Localization.Components;

namespace UI
{
	public static class TextUtils
	{
		private static readonly CultureInfo _culture;

		static TextUtils()
		{
		}

		public static string ToDecimalText(this int num)
		{
			return null;
		}

		public static string ToDecimalText(this long num)
		{
			return null;
		}

		public static void SetReference(this LocalizeStringEvent localizeStringEvent, IText reference)
		{
		}
	}
}
