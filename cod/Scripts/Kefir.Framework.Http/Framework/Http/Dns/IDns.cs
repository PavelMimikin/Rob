using System.Collections.Generic;
using System.Net;
using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Framework.Http.Dns
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IDns
	{
		IAwaiter<IEither<DnsError, IReadOnlyList<IPAddress>>> GetHostAddresses(string host);
	}
}
