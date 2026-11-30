using System.Threading.Tasks;
using DevToDev.Core.Internal.Networks.TransportClient;

namespace DevToDev.Core.Internal.Networks.Platform
{
	internal delegate Task<Response> PlatformHttpRequestSendDelegate(HttpRequest httpRequestMessage);
}
