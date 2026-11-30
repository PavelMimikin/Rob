using System;

namespace DevToDev.Core.External.Tools.Inject.Syntax
{
	internal static class ResolutionExtensions
	{
		public static T Get<T>(this IResolutionRoot root, string key = null)
		{
			return default(T);
		}

		public static T Get<T>(this IResolutionRoot root, Action<T> configurator, string key = null)
		{
			return default(T);
		}

		public static T TryGet<T>(this IResolutionRoot root, string key = null)
		{
			return default(T);
		}

		public static T TryGet<T>(this IResolutionRoot root, Action<T> configurator, string key = null)
		{
			return default(T);
		}

		private static T TryGet<T>(this IResolutionRoot root, Type type, string key)
		{
			return default(T);
		}
	}
}
