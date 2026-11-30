using System;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public sealed class IntegratedPlatformInterface : Handle
	{
		public const int ADDNOTIFYUSERLOGINSTATUSCHANGED_API_LATEST = 1;

		public const int CLEARUSERPRELOGOUTCALLBACK_API_LATEST = 1;

		public const int CREATEINTEGRATEDPLATFORMOPTIONSCONTAINER_API_LATEST = 1;

		public const int FINALIZEDEFERREDUSERLOGOUT_API_LATEST = 1;

		public const int INTEGRATEDPLATFORMOPTIONSCONTAINER_ADD_API_LATEST = 1;

		public const int OPTIONS_API_LATEST = 1;

		public const int SETUSERLOGINSTATUS_API_LATEST = 1;

		public const int SETUSERPRELOGOUTCALLBACK_API_LATEST = 1;

		public static readonly Utf8String WINDOWS_STEAM_IPT;

		public const int WINDOWS_STEAM_MAX_STEAMAPIINTERFACEVERSIONSARRAY_SIZE = 4096;

		public const int WINDOWS_STEAM_OPTIONS_API_LATEST = 3;

		public IntegratedPlatformInterface()
		{
		}

		public IntegratedPlatformInterface(IntPtr innerHandle)
		{
		}

		public ulong AddNotifyUserLoginStatusChanged(ref AddNotifyUserLoginStatusChangedOptions options, object clientData, OnUserLoginStatusChangedCallback callbackFunction)
		{
			return 0uL;
		}

		public void ClearUserPreLogoutCallback(ref ClearUserPreLogoutCallbackOptions options)
		{
		}

		public static Result CreateIntegratedPlatformOptionsContainer(ref CreateIntegratedPlatformOptionsContainerOptions options, out IntegratedPlatformOptionsContainer outIntegratedPlatformOptionsContainerHandle)
		{
			outIntegratedPlatformOptionsContainerHandle = null;
			return Result.Success;
		}

		public Result FinalizeDeferredUserLogout(ref FinalizeDeferredUserLogoutOptions options)
		{
			return Result.Success;
		}

		public void RemoveNotifyUserLoginStatusChanged(ulong notificationId)
		{
		}

		public Result SetUserLoginStatus(ref SetUserLoginStatusOptions options)
		{
			return Result.Success;
		}

		public Result SetUserPreLogoutCallback(ref SetUserPreLogoutCallbackOptions options, object clientData, OnUserPreLogoutCallback callbackFunction)
		{
			return Result.Success;
		}
	}
}
