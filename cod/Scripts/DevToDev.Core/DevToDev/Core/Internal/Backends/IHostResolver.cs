namespace DevToDev.Core.Internal.Backends
{
	internal interface IHostResolver
	{
		bool HasFallbacks { get; }

		string CurrentHost();

		string CurrentPathPrefix();

		HostSwitchResult SwitchToNextHost(string failedHost);

		bool MarkExhaustionIfNeeded();

		void ClearExhaustion();

		void Reset();
	}
}
