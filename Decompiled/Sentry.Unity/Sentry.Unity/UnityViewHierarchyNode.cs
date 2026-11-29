using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Unity;

public class UnityViewHierarchyNode : ViewHierarchyNode
{
	public string? Tag { get; set; }

	public string? Position { get; set; }

	public string? Rotation { get; set; }

	public string? Scale { get; set; }

	public bool? Active { get; set; }

	public List<string>? Extras { get; set; }

	public UnityViewHierarchyNode(string name)
		: base(null)
	{
	}

	protected override void WriteAdditionalProperties(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}
}
