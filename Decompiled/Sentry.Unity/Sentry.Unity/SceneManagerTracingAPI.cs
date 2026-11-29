using Sentry.Extensibility;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sentry.Unity;

public class SceneManagerTracingAPI : SceneManagerAPI
{
	public const string TransactionOperation = "scene.load";

	private const string SpanOperation = "scene.load";

	private const string SceneLoadOrigin = "auto.navigation.unity";

	private readonly IDiagnosticLogger? _logger;

	public SceneManagerTracingAPI(IDiagnosticLogger? logger)
	{
	}

	protected override AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame)
	{
		return null;
	}
}
