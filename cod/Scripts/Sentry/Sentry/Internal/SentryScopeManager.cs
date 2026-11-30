using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Sentry.Internal.ScopeStack;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class SentryScopeManager : IInternalScopeManager, ISentryScopeManager, IDisposable
	{
		[Nullable(0)]
		private sealed class ScopeSnapshot : IDisposable
		{
			private readonly SentryOptions _options;

			[Nullable(new byte[] { 1, 0, 1, 1 })]
			private readonly KeyValuePair<Scope, ISentryClient>[] _snapshot;

			private readonly SentryScopeManager _scopeManager;

			public ScopeSnapshot(SentryOptions options, [Nullable(new byte[] { 1, 0, 1, 1 })] KeyValuePair<Scope, ISentryClient>[] snapshot, SentryScopeManager scopeManager)
			{
			}

			public void Dispose()
			{
			}
		}

		[CompilerGenerated]
		private readonly IScopeStackContainer _003CScopeStackContainer_003Ek__BackingField;

		private readonly SentryOptions _options;

		[Nullable(new byte[] { 1, 1, 0, 1, 1 })]
		[CompilerGenerated]
		private readonly Func<KeyValuePair<Scope, ISentryClient>[]> _003CNewStack_003Ek__BackingField;

		public IScopeStackContainer ScopeStackContainer
		{
			[CompilerGenerated]
			get
			{
				return _003CScopeStackContainer_003Ek__BackingField;
			}
		}

		[Nullable(new byte[] { 1, 0, 1, 1 })]
		private KeyValuePair<Scope, ISentryClient>[] ScopeAndClientStack
		{
			get
			{
				return null;
			}
			[param: Nullable(new byte[] { 1, 0, 1, 1 })]
			set
			{
			}
		}

		[Nullable(new byte[] { 1, 1, 0, 1, 1 })]
		private Func<KeyValuePair<Scope, ISentryClient>[]> NewStack
		{
			[CompilerGenerated]
			get
			{
				return _003CNewStack_003Ek__BackingField;
			}
		}

		private bool IsGlobalMode
		{
			get
			{
				return false;
			}
		}

		public SentryScopeManager(SentryOptions options, ISentryClient rootClient)
		{
		}

		public KeyValuePair<Scope, ISentryClient> GetCurrent()
		{
			return default(KeyValuePair<Scope, ISentryClient>);
		}

		public void ConfigureScope([Nullable(new byte[] { 2, 1 })] Action<Scope> configureScope)
		{
		}

		public void ConfigureScope<TArg>([Nullable(new byte[] { 2, 1, 1 })] Action<Scope, TArg> configureScope, TArg arg)
		{
		}

		public Task ConfigureScopeAsync([Nullable(new byte[] { 2, 1, 1 })] Func<Scope, Task> configureScope)
		{
			return null;
		}

		public Task ConfigureScopeAsync<TArg>([Nullable(new byte[] { 2, 1, 1, 1 })] Func<Scope, TArg, Task> configureScope, TArg arg)
		{
			return null;
		}

		public void SetTag(string key, string value)
		{
		}

		public void UnsetTag(string key)
		{
		}

		public IDisposable PushScope()
		{
			return null;
		}

		[NullableContext(2)]
		public IDisposable PushScope<TState>(TState state)
		{
			return null;
		}

		public void RestoreScope(Scope savedScope)
		{
		}

		[NullableContext(2)]
		public void BindClient(ISentryClient client)
		{
		}

		public void Dispose()
		{
		}
	}
}
