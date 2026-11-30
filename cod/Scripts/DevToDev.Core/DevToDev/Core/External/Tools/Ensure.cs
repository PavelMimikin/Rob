using System;

namespace DevToDev.Core.External.Tools
{
	internal static class Ensure
	{
		public static void ArgumentNotNull(object argument, string name)
		{
		}

		public static void ReferenceNotNull(object reference, string name)
		{
		}

		public static void ArgumentNotNullOrEmpty(string argument, string name)
		{
		}

		public static void ArgumentNotNullOrEmpty<T>(T[] argument, string name)
		{
		}

		public static void Initialized(Type type, bool initialized)
		{
		}

		public static void NotInitialized(Type type, bool initialized)
		{
		}
	}
}
