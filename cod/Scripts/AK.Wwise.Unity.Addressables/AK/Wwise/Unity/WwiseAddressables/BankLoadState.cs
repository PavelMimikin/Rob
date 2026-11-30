namespace AK.Wwise.Unity.WwiseAddressables
{
	public enum BankLoadState
	{
		Unloaded = 0,
		WaitingForInitBankToLoad = 1,
		Loading = 2,
		Loaded = 3,
		LoadFailed = 4,
		TimedOut = 5,
		WaitingForPrepareEvent = 6
	}
}
