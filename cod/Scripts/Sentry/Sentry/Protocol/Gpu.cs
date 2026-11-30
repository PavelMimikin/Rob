using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol
{
	[NullableContext(2)]
	[Nullable(0)]
	public sealed class Gpu : ISentryJsonSerializable, ICloneable<Gpu>, IUpdatable<Gpu>, IUpdatable
	{
		[Nullable(1)]
		public const string Type = "gpu";

		public string Name { get; set; }

		public int? Id { get; set; }

		public string VendorId { get; set; }

		public string VendorName { get; set; }

		public int? MemorySize { get; set; }

		public string ApiType { get; set; }

		public bool? MultiThreadedRendering { get; set; }

		public string Version { get; set; }

		public string NpotSupport { get; set; }

		public int? MaxTextureSize { get; set; }

		public string GraphicsShaderLevel { get; set; }

		public bool? SupportsDrawCallInstancing { get; set; }

		public bool? SupportsRayTracing { get; set; }

		public bool? SupportsComputeShaders { get; set; }

		public bool? SupportsGeometryShaders { get; set; }

		[NullableContext(1)]
		internal Gpu Clone()
		{
			return null;
		}

		[NullableContext(1)]
		Gpu ICloneable<Gpu>.Clone()
		{
			return null;
		}

		[NullableContext(1)]
		internal void UpdateFrom(Gpu source)
		{
		}

		[NullableContext(1)]
		void IUpdatable.UpdateFrom(object source)
		{
		}

		[NullableContext(1)]
		void IUpdatable<Gpu>.UpdateFrom(Gpu source)
		{
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger _)
		{
		}

		[NullableContext(1)]
		public static Gpu FromJson(JsonElement json)
		{
			return null;
		}
	}
}
