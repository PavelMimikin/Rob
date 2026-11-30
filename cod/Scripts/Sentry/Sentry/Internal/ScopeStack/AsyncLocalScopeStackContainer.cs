using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Sentry.Internal.ScopeStack
{
	internal class AsyncLocalScopeStackContainer : IScopeStackContainer
	{
		[Nullable(new byte[] { 1, 2, 0, 1, 1 })]
		private readonly AsyncLocal<KeyValuePair<Scope, ISentryClient>[]> _asyncLocalScope;

		[Nullable(new byte[] { 2, 0, 1, 1 })]
		public KeyValuePair<Scope, ISentryClient>[] Stack
		{
			get
			{
				return null;
			}
			[param: Nullable(new byte[] { 2, 0, 1, 1 })]
			set
			{
			}
		}
	}
}
