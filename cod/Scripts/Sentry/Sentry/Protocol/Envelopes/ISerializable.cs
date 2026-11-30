using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;

namespace Sentry.Protocol.Envelopes
{
	[NullableContext(1)]
	public interface ISerializable
	{
		Task SerializeAsync(Stream stream, [Nullable(2)] IDiagnosticLogger logger, CancellationToken cancellationToken = default(CancellationToken));

		void Serialize(Stream stream, [Nullable(2)] IDiagnosticLogger logger);
	}
}
