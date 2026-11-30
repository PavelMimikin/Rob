using System.Collections.Generic;
using System.Net;

namespace Network.Connection
{
	public class ProxyAddressesModel
	{
		public IReadOnlyDictionary<string, List<IPAddress>> Addresses { get; set; }
	}
}
