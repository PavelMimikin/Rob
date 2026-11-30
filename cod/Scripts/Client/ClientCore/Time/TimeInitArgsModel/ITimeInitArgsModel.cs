namespace ClientCore.Time.TimeInitArgsModel
{
	public interface ITimeInitArgsModel
	{
		bool HasArgs { get; }

		long ServerRealTs { get; }

		long ServerTickStartTs { get; }

		long ServerTickIndex { get; }

		long ClientReceiveTs { get; }

		bool IsInitialized { get; set; }

		void SetArgs(long serverRealTs, long serverTickStartTs, long serverTickIndex, long clientReceiveTs);

		void Unset();
	}
}
