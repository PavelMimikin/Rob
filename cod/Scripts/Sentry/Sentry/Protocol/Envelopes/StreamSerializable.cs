using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;

namespace Sentry.Protocol.Envelopes
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class StreamSerializable : ISerializable, IDisposable
	{
		[CompilerGenerated]
		private readonly Stream _003CSource_003Ek__BackingField;

		public Stream Source
		{
			[CompilerGenerated]
			get
			{
				return _003CSource_003Ek__BackingField;
			}
		}

		public StreamSerializable(Stream source)
		{
		}

		public Task SerializeAsync(Stream stream, [Nullable(2)] IDiagnosticLogger logger, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public void Serialize(Stream stream, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public void Dispose()
		{
		}
	}
}
