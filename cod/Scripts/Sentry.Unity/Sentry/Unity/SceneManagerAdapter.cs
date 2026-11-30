using System;
using System.Runtime.CompilerServices;
using UnityEngine.SceneManagement;

namespace Sentry.Unity
{
	[NullableContext(2)]
	[Nullable(0)]
	internal sealed class SceneManagerAdapter : ISceneManager
	{
		[Nullable(1)]
		public static readonly SceneManagerAdapter Instance;

		public event Action<SceneAdapter, LoadSceneMode> SceneLoaded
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

		public event Action<SceneAdapter> SceneUnloaded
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

		public event Action<SceneAdapter, SceneAdapter> ActiveSceneChanged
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
			return default(SceneAdapter);
		}
	}
}
