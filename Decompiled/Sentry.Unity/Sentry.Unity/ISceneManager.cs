using System;
using UnityEngine.SceneManagement;

namespace Sentry.Unity;

internal interface ISceneManager
{
	event Action<SceneAdapter, LoadSceneMode> SceneLoaded;

	event Action<SceneAdapter> SceneUnloaded;

	event Action<SceneAdapter, SceneAdapter> ActiveSceneChanged;

	SceneAdapter GetActiveScene();
}
