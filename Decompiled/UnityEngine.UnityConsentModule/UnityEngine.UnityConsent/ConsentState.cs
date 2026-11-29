namespace UnityEngine.UnityConsent;

public struct ConsentState
{
	public ConsentStatus AdsIntent = ConsentStatus.Unspecified;

	public ConsentStatus AnalyticsIntent = ConsentStatus.Unspecified;

	public ConsentState()
	{
	}

	public override string ToString()
	{
		return null;
	}
}
