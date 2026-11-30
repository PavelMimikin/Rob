using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Sentry.Extensibility
{
	[NullableContext(1)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public interface INetworkStatusListener
	{
		bool Online { get; }

		Task WaitForNetworkOnlineAsync(CancellationToken cancellationToken);
	}
}
