using System.Runtime.CompilerServices;

namespace Sentry
{
	public class DefaultSentryScopeStateProcessor : ISentryScopeStateProcessor
	{
		[Nullable(1)]
		private static readonly char[] TrimFilter;

		[NullableContext(1)]
		public void Apply(Scope scope, object state)
		{
		}
	}
}
