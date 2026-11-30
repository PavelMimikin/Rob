using System.Collections.Generic;
using DevToDev.Core.External.Modules.Analytics;
using DevToDev.Core.External.Modules.Logging;

namespace DevToDev.Analytics.UnityWrapper.Windows.Convert
{
	internal static class CoreConverter
	{
		public static bool? Convert(DTDTrackingStatus trackingStatus)
		{
			return null;
		}

		public static DTDLogLevel Convert(ELogLevel logLevel)
		{
			return DTDLogLevel.Unknown;
		}

		public static ELogLevel Convert(DTDLogLevel logLevel)
		{
			return ELogLevel.Unknown;
		}

		public static EAccrualType Convert(DTDAccrualType accrualType)
		{
			return EAccrualType.Earned;
		}

		public static EReferralProperty Convert(DTDReferralProperty referralProperty)
		{
			return EReferralProperty.Source;
		}

		public static IReadOnlyDictionary<EReferralProperty, string> Convert(IDictionary<DTDReferralProperty, string> referrerData)
		{
			return null;
		}
	}
}
