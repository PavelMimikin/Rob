using System.Collections.Generic;
using DevToDev.Analytics.ABTest;
using DevToDev.Analytics.UnityWrapper.Windows;

namespace DevToDev.Analytics.Platform.Windows.Utils
{
	internal static class NativeConverter
	{
		static NativeConverter()
		{
		}

		public static DevToDev.Analytics.UnityWrapper.Windows.DTDLogLevel ConvertToNative(DTDLogLevel logLevel)
		{
			return DevToDev.Analytics.UnityWrapper.Windows.DTDLogLevel.Unknown;
		}

		public static DevToDev.Analytics.UnityWrapper.Windows.IDTDRemoteConfigListener ConvertToNative(DevToDev.Analytics.ABTest.IDTDRemoteConfigListener configListener)
		{
			return null;
		}

		public static DTDLogLevel ConvertFromNative(DevToDev.Analytics.UnityWrapper.Windows.DTDLogLevel logLevel)
		{
			return DTDLogLevel.Unknown;
		}

		public static DevToDev.Analytics.UnityWrapper.Windows.DTDAnalyticsConfiguration ConvertToNative(DTDAnalyticsConfiguration config)
		{
			return null;
		}

		public static DevToDev.Analytics.UnityWrapper.Windows.DTDCustomEventParameters ConvertToNative(DTDCustomEventParameters parameters)
		{
			return null;
		}

		public static DevToDev.Analytics.UnityWrapper.Windows.DTDAccrualType ConvertToNative(DTDAccrualType accrualType)
		{
			return DevToDev.Analytics.UnityWrapper.Windows.DTDAccrualType.Earned;
		}

		public static DevToDev.Analytics.UnityWrapper.Windows.DTDStartProgressionEventParameters ConvertToNative(DTDStartProgressionEventParameters parameters)
		{
			return null;
		}

		public static DevToDev.Analytics.UnityWrapper.Windows.DTDFinishProgressionEventParameters ConvertToNative(DTDFinishProgressionEventParameters parameters)
		{
			return null;
		}

		public static DevToDev.Analytics.UnityWrapper.Windows.DTDSocialNetwork ConvertToNative(DTDSocialNetwork socialNetwork)
		{
			return null;
		}

		public static DevToDev.Analytics.UnityWrapper.Windows.DTDReferralProperty ConvertToNative(DTDReferralProperty referralProperty)
		{
			return DevToDev.Analytics.UnityWrapper.Windows.DTDReferralProperty.Source;
		}

		public static IDictionary<DevToDev.Analytics.UnityWrapper.Windows.DTDReferralProperty, string> ConvertToNative(IDictionary<DTDReferralProperty, string> referrerData)
		{
			return null;
		}

		public static DevToDev.Analytics.ABTest.DTDRemoteConfigReceiveResult ConvertFromNative(DevToDev.Analytics.UnityWrapper.Windows.DTDRemoteConfigReceiveResult native)
		{
			return DevToDev.Analytics.ABTest.DTDRemoteConfigReceiveResult.Failure;
		}

		public static DevToDev.Analytics.ABTest.DTDRemoteConfigChangeResult ConvertFromNative(DevToDev.Analytics.UnityWrapper.Windows.DTDRemoteConfigChangeResult native)
		{
			return DevToDev.Analytics.ABTest.DTDRemoteConfigChangeResult.Failure;
		}

		public static DevToDev.Analytics.ABTest.DTDRemoteConfigValue ConvertFromNative(DevToDev.Analytics.UnityWrapper.Windows.DTDRemoteConfigValue native)
		{
			return null;
		}
	}
}
