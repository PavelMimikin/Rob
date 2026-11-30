using System.Collections.Generic;

namespace DevToDev.Core.Internal.Backends
{
	internal sealed class HostResolver : IHostResolver
	{
		private readonly string primaryHost;

		private readonly string primaryPathPrefix;

		private readonly IReadOnlyList<string> fallbackHosts;

		private readonly object syncRoot;

		private int activeIndex;

		private bool exhaustionLogged;

		public bool HasFallbacks
		{
			get
			{
				return false;
			}
		}

		private int TotalHostsCount
		{
			get
			{
				return 0;
			}
		}

		public HostResolver(string primary, string primaryPathPrefix = null, IEnumerable<string> fallbacks = null)
		{
		}

		public string CurrentHost()
		{
			return null;
		}

		public string CurrentPathPrefix()
		{
			return null;
		}

		public HostSwitchResult SwitchToNextHost(string failedHost)
		{
			return default(HostSwitchResult);
		}

		public bool MarkExhaustionIfNeeded()
		{
			return false;
		}

		public void ClearExhaustion()
		{
		}

		public void Reset()
		{
		}

		private string GetHostAt(int index)
		{
			return null;
		}
	}
}
