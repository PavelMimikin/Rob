using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Sentry.Internal
{
	[NullableContext(1)]
	internal interface IPing
	{
		Task<bool> IsAvailableAsync(CancellationToken cancellationToken);
	}
}
