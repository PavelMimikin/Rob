using System.Threading.Tasks;

namespace DevToDev.Core.Internal.Networks.TransportClient
{
	internal interface IHttpTransportClient
	{
		Task<Response> SendAsync(HttpRequest request);

		void Dispose();
	}
}
