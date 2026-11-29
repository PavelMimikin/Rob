namespace AK.Wwise.Unity.WwiseAddressables;

public enum BankLoadState
{
	Unloaded,
	WaitingForInitBankToLoad,
	Loading,
	Loaded,
	LoadFailed,
	TimedOut,
	WaitingForPrepareEvent
}
