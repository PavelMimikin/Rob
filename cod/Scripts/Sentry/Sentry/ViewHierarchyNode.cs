using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class ViewHierarchyNode : ISentryJsonSerializable
	{
		[Nullable(new byte[] { 2, 1 })]
		private List<ViewHierarchyNode> _children;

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

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		protected abstract void WriteAdditionalProperties(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger);
	}
}
