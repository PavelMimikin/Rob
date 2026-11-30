namespace ClientCore.Time.TimeInitArgsModel
{
	public class TimeInitArgsModel : ITimeInitArgsModel
	{
		private bool _isSet;

		private long _serverRealTs;

		private long _serverTickStartTs;

		private long _serverTickIndex;

		private long _clientReceiveTs;

		public bool HasArgs
		{
			get
			{
				return false;
			}
		}

		public long ServerRealTs
		{
			get
			{
				return 0L;
			}
		}

		public long ServerTickStartTs
		{
			get
			{
				return 0L;
			}
		}

		public long ServerTickIndex
		{
			get
			{
				return 0L;
			}
		}

		public long ClientReceiveTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsInitialized { get; set; }

		public void SetArgs(long serverRealTs, long serverTickStartTs, long serverTickIndex, long clientReceiveTs)
		{
		}

		public void Unset()
		{
		}
	}
}
