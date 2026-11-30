namespace UnityEngine.Rendering.Universal
{
	public static class LightCookieManagerExtension
	{
		private static Cubemap _whiteCubemap;

		private static bool LightTypeSupportedByLightCookieManager(LightType lightType)
		{
			return false;
		}

		public static bool SkipLightsWithNullCookie(Light light)
		{
			return false;
		}

		public static Texture GetWhiteCookie(LightType lightType)
		{
			return null;
		}
	}
}
