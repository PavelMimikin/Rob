using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Sentry.Unity.Integrations;

public sealed class ApplicationAdapter : IApplication
{
	public static readonly ApplicationAdapter Instance;

	[CompilerGenerated]
	private LogCallback? m_LogMessageReceived;

	[CompilerGenerated]
	private Action? m_LowMemory;

	[CompilerGenerated]
	private Action? m_Quitting;

	public string ActiveSceneName => null;

	public bool IsEditor => false;

	public string ProductName => null;

	public string Version => null;

	public string BuildGUID => null;

	public string UnityVersion => null;

	public string PersistentDataPath => null;

	public RuntimePlatform Platform => (RuntimePlatform)0;

	public event LogCallback LogMessageReceived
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

	public event Action? LowMemory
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

	public event Action? Quitting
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

	private ApplicationAdapter()
	{
	}

	private void OnLogMessageReceived(string condition, string stackTrace, LogType type)
	{
	}

	private void OnLowMemory()
	{
	}

	private void OnQuitting()
	{
	}
}
