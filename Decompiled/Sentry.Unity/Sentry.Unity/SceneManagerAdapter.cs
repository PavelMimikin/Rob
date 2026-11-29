using System;
using System.Runtime.CompilerServices;
using UnityEngine.SceneManagement;

namespace Sentry.Unity;

internal sealed class SceneManagerAdapter : ISceneManager
{
	[CompilerGenerated]
	private Action<SceneAdapter, LoadSceneMode>? m_SceneLoaded;

	[CompilerGenerated]
	private Action<SceneAdapter>? m_SceneUnloaded;

	[CompilerGenerated]
	private Action<SceneAdapter, SceneAdapter>? m_ActiveSceneChanged;

	public static readonly SceneManagerAdapter Instance;

	public event Action<SceneAdapter, LoadSceneMode>? SceneLoaded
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

	public event Action<SceneAdapter>? SceneUnloaded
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

	public event Action<SceneAdapter, SceneAdapter>? ActiveSceneChanged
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

	private SceneManagerAdapter()
	{
	}

	public SceneAdapter GetActiveScene()
	{
		return default;
	}
}
