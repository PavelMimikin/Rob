using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal.ScopeStack
{
	internal interface IScopeStackContainer
	{
		[Nullable(new byte[] { 2, 0, 1, 1 })]
		KeyValuePair<Scope, ISentryClient>[] Stack
		{
			get; [param: Nullable(new byte[] { 2, 0, 1, 1 })]
			set;
		}
	}
}
