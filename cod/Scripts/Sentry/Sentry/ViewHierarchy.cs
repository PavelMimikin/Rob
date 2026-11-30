using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class ViewHierarchy : ISentryJsonSerializable
	{
		[CompilerGenerated]
		private readonly List<ViewHierarchyNode> _003CWindows_003Ek__BackingField;

		public string RenderingSystem { get; set; }

		public List<ViewHierarchyNode> Windows
		{
			[CompilerGenerated]
			get
			{
				return _003CWindows_003Ek__BackingField;
			}
		}

		public ViewHierarchy(string renderingSystem)
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}
	}
}
