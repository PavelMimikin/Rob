using System.Collections.Generic;
using System.Net;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Framework.Http.Dns;

public interface IDns
{
	IAwaiter<IEither<DnsError, IReadOnlyList<IPAddress>>> GetHostAddresses(string host);
}
