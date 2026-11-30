namespace UnityEngine.UnityConsent
{
	public struct ConsentState
	{
		public ConsentStatus AdsIntent;

		public ConsentStatus AnalyticsIntent;

		public ConsentState()
		{
			AdsIntent = ConsentStatus.Unspecified;
			AnalyticsIntent = ConsentStatus.Unspecified;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
