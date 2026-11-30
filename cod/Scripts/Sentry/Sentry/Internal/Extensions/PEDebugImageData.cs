using System.Runtime.CompilerServices;

namespace Sentry.Internal.Extensions
{
	[NullableContext(2)]
	[Nullable(0)]
	internal sealed class PEDebugImageData
	{
		[Nullable(1)]
		public string Type
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		public string ImageAddress { get; set; }

		public long? ImageSize { get; set; }

		public string DebugId { get; set; }

		public string DebugChecksum { get; set; }

		public string DebugFile { get; set; }

		public string CodeId { get; set; }
	}
}
