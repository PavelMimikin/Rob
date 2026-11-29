using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;

namespace Sentry.Internal;

internal sealed class AppDomainAdapter : IAppDomain
{
	[CompilerGenerated]
	private UnhandledExceptionEventHandler? m_UnhandledException;

	[CompilerGenerated]
	private EventHandler? m_ProcessExit;

	[CompilerGenerated]
	private EventHandler<UnobservedTaskExceptionEventArgs>? m_UnobservedTaskException;

	public static AppDomainAdapter Instance { get; }

	public event UnhandledExceptionEventHandler? UnhandledException
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event EventHandler? ProcessExit
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event EventHandler<UnobservedTaskExceptionEventArgs>? UnobservedTaskException
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private AppDomainAdapter()
	{
	}

	private void OnProcessExit(object? sender, EventArgs e)
	{
	}

	[HandleProcessCorruptedStateExceptions]
	private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
	}

	[HandleProcessCorruptedStateExceptions]
	private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
	{
	}
}
