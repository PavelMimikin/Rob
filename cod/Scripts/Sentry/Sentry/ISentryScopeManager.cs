using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Sentry
{
	[NullableContext(1)]
	public interface ISentryScopeManager
	{
		void ConfigureScope(Action<Scope> configureScope);

		void ConfigureScope<TArg>(Action<Scope, TArg> configureScope, TArg arg);

		Task ConfigureScopeAsync(Func<Scope, Task> configureScope);

		Task ConfigureScopeAsync<TArg>(Func<Scope, TArg, Task> configureScope, TArg arg);

		void SetTag(string key, string value);

		void UnsetTag(string key);

		void BindClient(ISentryClient client);

		IDisposable PushScope();

		IDisposable PushScope<TState>(TState state);
	}
}
