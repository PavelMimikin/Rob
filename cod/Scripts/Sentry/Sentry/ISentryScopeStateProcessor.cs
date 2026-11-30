using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	public interface ISentryScopeStateProcessor
	{
		void Apply(Scope scope, object state);
	}
}
