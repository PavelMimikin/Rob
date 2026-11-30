using System;
using System.Runtime.CompilerServices;
using UnityEngine.SceneManagement;

namespace Sentry.Unity
{
	[NullableContext(1)]
	internal interface ISceneManager
	{
		event Action<SceneAdapter, LoadSceneMode> SceneLoaded;

		event Action<SceneAdapter> SceneUnloaded;

		event Action<SceneAdapter, SceneAdapter> ActiveSceneChanged;

		SceneAdapter GetActiveScene();
	}
}
