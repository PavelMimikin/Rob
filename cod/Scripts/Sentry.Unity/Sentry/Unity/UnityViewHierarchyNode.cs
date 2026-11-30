using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Unity
{
	[NullableContext(2)]
	[Nullable(0)]
	public class UnityViewHierarchyNode : ViewHierarchyNode
	{
		public string Tag { get; set; }

		public string Position { get; set; }

		public string Rotation { get; set; }

		public string Scale { get; set; }

		public bool? Active { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public List<string> Extras
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		[NullableContext(1)]
		public UnityViewHierarchyNode(string name)
			: base(null)
		{
		}

		[NullableContext(1)]
		protected override void WriteAdditionalProperties(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}
	}
}
