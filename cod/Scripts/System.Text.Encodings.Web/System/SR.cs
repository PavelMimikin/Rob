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

		private static bool GetUsingResourceKeysSwitchValue()
		{
			return false;
		}

		internal static bool UsingResourceKeys()
		{
			return false;
		}

		private static string GetResourceString(string resourceKey)
		{
			return null;
		}
	}
}
