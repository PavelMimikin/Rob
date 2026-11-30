using System;

namespace Epic.OnlineServices.UI
{
	public sealed class UIInterface : Handle
	{
		public const int ACKNOWLEDGECORRELATIONID_API_LATEST = 1;

		public const int ACKNOWLEDGEEVENTID_API_LATEST = 1;

		public const int ADDNOTIFYDISPLAYSETTINGSUPDATED_API_LATEST = 1;

		public const int ADDNOTIFYMEMORYMONITOROPTIONS_API_LATEST = 1;

		public const int ADDNOTIFYMEMORYMONITOR_API_LATEST = 1;

		public const int ADDNOTIFYONSCREENKEYBOARDREQUESTED_API_LATEST = 1;

		public const int CONFIGUREONSCREENKEYBOARD_API_LATEST = 1;

		public const int EVENTID_INVALID = 0;

		public const int GETFRIENDSEXCLUSIVEINPUT_API_LATEST = 1;

		public const int GETFRIENDSVISIBLE_API_LATEST = 1;

		public const int GETTOGGLEFRIENDSBUTTON_API_LATEST = 1;

		public const int GETTOGGLEFRIENDSKEY_API_LATEST = 1;

		public const int HIDEFRIENDS_API_LATEST = 1;

		public const int ISSOCIALOVERLAYPAUSED_API_LATEST = 1;

		public const int PAUSESOCIALOVERLAY_API_LATEST = 1;

		public const int PREPRESENT_API_LATEST = 1;

		public const int RECT_API_LATEST = 1;

		public const int REPORTINPUTSTATE_API_LATEST = 2;

		public const int SETDISPLAYPREFERENCE_API_LATEST = 1;

		public const int SETTOGGLEFRIENDSBUTTON_API_LATEST = 1;

		public const int SETTOGGLEFRIENDSKEY_API_LATEST = 1;

		public const int SHOWBLOCKPLAYER_API_LATEST = 1;

		public const int SHOWFRIENDS_API_LATEST = 1;

		public const int SHOWNATIVEPROFILE_API_LATEST = 1;

		public const int SHOWREPORTPLAYER_API_LATEST = 1;

		public UIInterface()
		{
		}

		public UIInterface(IntPtr innerHandle)
		{
		}

		public Result AcknowledgeEventId(ref AcknowledgeEventIdOptions options)
		{
			return Result.Success;
		}

		public ulong AddNotifyDisplaySettingsUpdated(ref AddNotifyDisplaySettingsUpdatedOptions options, object clientData, OnDisplaySettingsUpdatedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyMemoryMonitor(ref AddNotifyMemoryMonitorOptions options, object clientData, OnMemoryMonitorCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyOnScreenKeyboardRequested(ref AddNotifyOnScreenKeyboardRequestedOptions options, object clientData, OnScreenKeyboardRequestedCallback notificationFn)
		{
			return 0uL;
		}

		public Result ConfigureOnScreenKeyboard(ref ConfigureOnScreenKeyboardOptions options)
		{
			return Result.Success;
		}

		public bool GetFriendsExclusiveInput(ref GetFriendsExclusiveInputOptions options)
		{
			return false;
		}

		public bool GetFriendsVisible(ref GetFriendsVisibleOptions options)
		{
			return false;
		}

		public NotificationLocation GetNotificationLocationPreference()
		{
			return NotificationLocation.TopLeft;
		}

		public InputStateButtonFlags GetToggleFriendsButton(ref GetToggleFriendsButtonOptions options)
		{
			return InputStateButtonFlags.None;
		}

		public KeyCombination GetToggleFriendsKey(ref GetToggleFriendsKeyOptions options)
		{
			return KeyCombination.None;
		}

		public void HideFriends(ref HideFriendsOptions options, object clientData, OnHideFriendsCallback completionDelegate)
		{
		}

		public bool IsSocialOverlayPaused(ref IsSocialOverlayPausedOptions options)
		{
			return false;
		}

		public bool IsValidButtonCombination(InputStateButtonFlags buttonCombination)
		{
			return false;
		}

		public bool IsValidKeyCombination(KeyCombination keyCombination)
		{
			return false;
		}

		public Result PauseSocialOverlay(ref PauseSocialOverlayOptions options)
		{
			return Result.Success;
		}

		public Result PrePresent(ref PrePresentOptions options)
		{
			return Result.Success;
		}

		public void RemoveNotifyDisplaySettingsUpdated(ulong id)
		{
		}

		public void RemoveNotifyMemoryMonitor(ulong id)
		{
		}

		public void RemoveNotifyOnScreenKeyboardRequested(ulong id)
		{
		}

		public Result ReportInputState(ref ReportInputStateOptions options)
		{
			return Result.Success;
		}

		public Result SetDisplayPreference(ref SetDisplayPreferenceOptions options)
		{
			return Result.Success;
		}

		public Result SetToggleFriendsButton(ref SetToggleFriendsButtonOptions options)
		{
			return Result.Success;
		}

		public Result SetToggleFriendsKey(ref SetToggleFriendsKeyOptions options)
		{
			return Result.Success;
		}

		public void ShowBlockPlayer(ref ShowBlockPlayerOptions options, object clientData, OnShowBlockPlayerCallback completionDelegate)
		{
		}

		public void ShowFriends(ref ShowFriendsOptions options, object clientData, OnShowFriendsCallback completionDelegate)
		{
		}

		public void ShowNativeProfile(ref ShowNativeProfileOptions options, object clientData, OnShowNativeProfileCallback completionDelegate)
		{
		}

		public void ShowReportPlayer(ref ShowReportPlayerOptions options, object clientData, OnShowReportPlayerCallback completionDelegate)
		{
		}
	}
}
