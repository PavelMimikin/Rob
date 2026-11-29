using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Internal;

internal sealed class ThreadPoolInfo : ISentryJsonSerializable
{
	public int MinWorkerThreads { get; }

	public int MinCompletionPortThreads { get; }

	public int MaxWorkerThreads { get; }

	public int MaxCompletionPortThreads { get; }

	public int AvailableWorkerThreads { get; }

	public int AvailableCompletionPortThreads { get; }

	public ThreadPoolInfo(int minWorkerThreads, int minCompletionPortThreads, int maxWorkerThreads, int maxCompletionPortThreads, int availableWorkerThreads, int availableCompletionPortThreads)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}
}
