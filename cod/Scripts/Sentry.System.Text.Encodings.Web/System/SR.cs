using System.Resources;

namespace System
{
	internal static class SR
	{
		private static readonly bool s_usingResourceKeys;

		private static ResourceManager s_resourceManager;

		internal static ResourceManager ResourceManager
		{
			get
			{
				return null;
			}
		}

		internal static string TextEncoderDoesNotImplementMaxOutputCharsPerInputChar
		{
			get
			{
				return null;
			}
		}

		internal static bool UsingResourceKeys()
		{
			return false;
		}

		private static string GetResourceString(string resourceKey)
		{
			return null;
		}

		private static string GetResourceString(string resourceKey, string defaultString)
		{
			return null;
		}

		internal static string Format(string resourceFormat, object p1)
		{
			return null;
		}

		internal static string Format(string resourceFormat, object p1, object p2)
		{
			return null;
		}

		internal static string Format(string resourceFormat, object p1, object p2, object p3)
		{
			return null;
		}

		internal static string Format(string resourceFormat, params object[] args)
		{
			return null;
		}

		internal static string Format(IFormatProvider provider, string resourceFormat, object p1)
		{
			return null;
		}

		internal static string Format(IFormatProvider provider, string resourceFormat, object p1, object p2)
		{
			return null;
		}

		internal static string Format(IFormatProvider provider, string resourceFormat, object p1, object p2, object p3)
		{
			return null;
		}

		internal static string Format(IFormatProvider provider, string resourceFormat, params object[] args)
		{
			return null;
		}
	}
}
