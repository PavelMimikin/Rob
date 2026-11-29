using System.Collections.Generic;
using System.Threading;

namespace Sentry.Internal.ScopeStack;

internal class AsyncLocalScopeStackContainer : IScopeStackContainer
{
	private readonly AsyncLocal<KeyValuePair<Scope, ISentryClient>[]?> _asyncLocalScope;

	public KeyValuePair<Scope, ISentryClient>[]? Stack
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}
