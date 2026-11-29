using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Sentry.Internal.ScopeStack;

namespace Sentry.Internal;

internal sealed class SentryScopeManager : IInternalScopeManager, ISentryScopeManager, IDisposable
{
	private sealed class ScopeSnapshot : IDisposable
	{
		private readonly SentryOptions _options;

		private readonly KeyValuePair<Scope, ISentryClient>[] _snapshot;

		private readonly SentryScopeManager _scopeManager;

		public ScopeSnapshot(SentryOptions options, KeyValuePair<Scope, ISentryClient>[] snapshot, SentryScopeManager scopeManager)
		{
		}

		public void Dispose()
		{
		}
	}

	private readonly SentryOptions _options;

	public IScopeStackContainer ScopeStackContainer { get; }

	private KeyValuePair<Scope, ISentryClient>[] ScopeAndClientStack
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private Func<KeyValuePair<Scope, ISentryClient>[]> NewStack { get; }

	private bool IsGlobalMode => false;

	public SentryScopeManager(SentryOptions options, ISentryClient rootClient)
	{
	}

	public KeyValuePair<Scope, ISentryClient> GetCurrent()
	{
		return default;
	}

	public void ConfigureScope(Action<Scope>? configureScope)
	{
	}

	public void ConfigureScope<TArg>(Action<Scope, TArg>? configureScope, TArg arg) where TArg : notnull
	{
	}

	public Task ConfigureScopeAsync(Func<Scope, Task>? configureScope)
	{
		return null;
	}

	public Task ConfigureScopeAsync<TArg>(Func<Scope, TArg, Task>? configureScope, TArg arg) where TArg : notnull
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

	public IDisposable? PushScope<TState>(TState? state)
	{
		return null;
	}

	public void RestoreScope(Scope savedScope)
	{
	}

	public void BindClient(ISentryClient? client)
	{
	}

	public void Dispose()
	{
	}
}
