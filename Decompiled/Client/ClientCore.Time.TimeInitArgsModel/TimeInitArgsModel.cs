namespace ClientCore.Time.TimeInitArgsModel;

public class TimeInitArgsModel : ITimeInitArgsModel
{
	private bool _isSet;

	private long _serverRealTs;

	private long _serverTickStartTs;

	private long _serverTickIndex;

	private long _clientReceiveTs;

	public bool HasArgs => false;

	public long ServerRealTs => 0L;

	public long ServerTickStartTs => 0L;

	public long ServerTickIndex => 0L;

	public long ClientReceiveTs => 0L;

	public bool IsInitialized { get; set; }

	public void SetArgs(long serverRealTs, long serverTickStartTs, long serverTickIndex, long clientReceiveTs)
	{
	}

	public void Unset()
	{
	}
}
