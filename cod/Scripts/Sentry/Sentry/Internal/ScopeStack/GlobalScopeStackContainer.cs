using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal.ScopeStack
{
	internal class GlobalScopeStackContainer : IScopeStackContainer
	{
		[Nullable(new byte[] { 2, 0, 1, 1 })]
		[field: Nullable(new byte[] { 2, 0, 1, 1 })]
		public KeyValuePair<Scope, ISentryClient>[] Stack
		{
			get; [param: Nullable(new byte[] { 2, 0, 1, 1 })]
			set;
		}
	}
}
