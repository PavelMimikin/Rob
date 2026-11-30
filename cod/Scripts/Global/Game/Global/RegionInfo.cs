using System.Collections.Generic;
using Models.References;

namespace Game.Global
{
	public class RegionInfo
	{
		public RegionClusterDescription Region;

		public int PingAddressIndex;

		public long LastPingTs;

		public bool WasPingAttempted;

		public int Ping;

		public bool IsRequesting;

		public IReadOnlyList<string> Addresses { get; set; }

		public bool WasPinged
		{
			get
			{
				return false;
			}
		}

		public void IncIndex()
		{
		}
	}
}
