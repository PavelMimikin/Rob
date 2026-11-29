using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

public abstract class ViewHierarchyNode : ISentryJsonSerializable
{
	private List<ViewHierarchyNode>? _children;

	public string Type { get; set; }

	public List<ViewHierarchyNode> Children
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	protected ViewHierarchyNode(string type)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	protected abstract void WriteAdditionalProperties(Utf8JsonWriter writer, IDiagnosticLogger? logger);
}
