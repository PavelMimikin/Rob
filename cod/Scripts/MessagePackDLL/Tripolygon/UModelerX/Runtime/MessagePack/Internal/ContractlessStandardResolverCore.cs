using Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal
{
	internal sealed class ContractlessStandardResolverCore : IFormatterResolver
	{
		private static class FormatterCache<T>
		{
			public static readonly IMessagePackFormatter<T> formatter;

			static FormatterCache()
			{
			}
		}

		public static readonly IFormatterResolver Instance;

		private static readonly IFormatterResolver[] resolvers;

		private ContractlessStandardResolverCore()
		{
		}

		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return null;
		}
	}
}
