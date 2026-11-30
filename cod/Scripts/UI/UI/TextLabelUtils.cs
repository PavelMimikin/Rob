using System;

namespace UI
{
	internal static class TextLabelUtils
	{
		private static readonly Type LocalizedString;

		internal static Configuration GetConfiguration(Type t)
		{
			return Configuration.Box;
		}

		internal static ILocalizationArgument<T> Create<T>(Configuration configuration)
		{
			return null;
		}
	}
}
