using System;
using Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

namespace Tripolygon.UModelerX.Runtime.MessagePack
{
	public static class FormatterResolverExtensions
	{
		public static IMessagePackFormatter<T> GetFormatterWithVerify<T>(this IFormatterResolver resolver)
		{
			return null;
		}

		public static object GetFormatterDynamic(this IFormatterResolver resolver, Type type)
		{
			return null;
		}
	}
}
