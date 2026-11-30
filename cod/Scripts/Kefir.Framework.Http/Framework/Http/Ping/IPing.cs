using System.Net;
using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Framework.Http.Ping
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IPing
	{
		IAwaiter<IEither<PingError, long>> GetPing(IPAddress ipAddress);
	}
}
