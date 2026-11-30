using System.Runtime.CompilerServices;
using Sentry.Extensibility;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	public class SceneManagerTracingAPI : SceneManagerAPI
	{
		public const string TransactionOperation = "scene.load";

		private const string SpanOperation = "scene.load";

		private const string SceneLoadOrigin = "auto.navigation.unity";

		[Nullable(2)]
		private readonly IDiagnosticLogger _logger;

		[NullableContext(2)]
		public SceneManagerTracingAPI(IDiagnosticLogger logger)
		{
		}

		protected override AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame)
		{
			return null;
		}
	}
}
