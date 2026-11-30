namespace DevToDev.Analytics.ABTest
{
	internal interface IDTDConfigListenerWrapper
	{
		IDTDRemoteConfigListener ConfigListener { set; }
	}
}
