using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

public sealed class ViewHierarchy : ISentryJsonSerializable
{
	public string RenderingSystem { get; set; }

	public List<ViewHierarchyNode> Windows { get; }

	public ViewHierarchy(string renderingSystem)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}
}
