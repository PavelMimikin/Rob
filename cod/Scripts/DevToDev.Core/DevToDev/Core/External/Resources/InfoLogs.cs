using DevToDev.Core.Internal.Backends.Json.Identification;
using DevToDev.Core.Internal.Domain.Entities.Events;

namespace DevToDev.Core.External.Resources
{
	internal static class InfoLogs
	{
		public static string AnalyticsSdkIsInitializing()
		{
			return null;
		}

		public static string SdkNotActiveBecauseTrackingIsDisable()
		{
			return null;
		}

		public static string UserIdChangedTo(string fromUserId, string toUserId)
		{
			return null;
		}

		public static string UserIdRenamedTo(string fromUserId, string toUserId)
		{
			return null;
		}

		public static string SetLevelForUser(long level, string userId)
		{
			return null;
		}

		public static string TrackingStatusIsAlready(bool value)
		{
			return null;
		}

		public static string ActivateProgressionEvent(string name)
		{
			return null;
		}

		public static string FinishProgressionEvent(string name)
		{
			return null;
		}

		public static string TutorialStepIsSaved(long step)
		{
			return null;
		}

		public static string ReferrerHasBeenSent()
		{
			return null;
		}

		public static string TrackingStatusIs(bool value)
		{
			return null;
		}

		public static string UserCardValueForKeyWasSet<T>(string key, T value)
		{
			return null;
		}

		public static string UserCardNewValueForKeyWasIncremented<T>(string key, T value)
		{
			return null;
		}

		public static string UserCardPropertiesWereUnset(string[] keys)
		{
			return null;
		}

		public static string UserCardDataWasCleared()
		{
			return null;
		}

		public static string CreateNewEvent(IEventEntity eventData)
		{
			return null;
		}

		public static string TryingToSendReport(string uuid)
		{
			return null;
		}

		public static string ReportHasBeenSent(string uuid)
		{
			return null;
		}

		public static string SendBufferedEventForUser(string userId)
		{
			return null;
		}

		public static string ApplicationVersionHasBeenChanged(string fromVersion, string toVersion)
		{
			return null;
		}

		public static string UserHasBeenActivated(string userId)
		{
			return null;
		}

		public static string UserHasBeenCreated(string userId)
		{
			return null;
		}

		public static string ActivityHasBeenStarted()
		{
			return null;
		}

		public static string ActivityHasBeenStopped()
		{
			return null;
		}

		public static string UserDataUpdated(string userId, UserDataJson userDataJson)
		{
			return null;
		}
	}
}
