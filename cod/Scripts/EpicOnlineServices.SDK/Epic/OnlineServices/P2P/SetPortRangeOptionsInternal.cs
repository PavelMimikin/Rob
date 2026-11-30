using System;

namespace Epic.OnlineServices.P2P
{
	internal struct SetPortRangeOptionsInternal : ISettable<SetPortRangeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private ushort m_Port;

		private ushort m_MaxAdditionalPortsToTry;

		public void Set(ref SetPortRangeOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
