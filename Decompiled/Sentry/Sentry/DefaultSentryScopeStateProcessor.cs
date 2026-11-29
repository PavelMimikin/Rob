namespace Sentry;

public class DefaultSentryScopeStateProcessor : ISentryScopeStateProcessor
{
	private static readonly char[] TrimFilter;

	public void Apply(Scope scope, object state)
	{
	}
}
