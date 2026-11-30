using System;

namespace Epic.OnlineServices.RTCAudio
{
	public sealed class RTCAudioInterface : Handle
	{
		public const int ADDNOTIFYAUDIOBEFORERENDER_API_LATEST = 1;

		public const int ADDNOTIFYAUDIOBEFORESEND_API_LATEST = 1;

		public const int ADDNOTIFYAUDIODEVICESCHANGED_API_LATEST = 1;

		public const int ADDNOTIFYAUDIOINPUTSTATE_API_LATEST = 1;

		public const int ADDNOTIFYAUDIOOUTPUTSTATE_API_LATEST = 1;

		public const int ADDNOTIFYPARTICIPANTUPDATED_API_LATEST = 1;

		public const int AUDIOBUFFER_API_LATEST = 1;

		public const int AUDIOINPUTDEVICEINFO_API_LATEST = 1;

		public const int AUDIOOUTPUTDEVICEINFO_API_LATEST = 1;

		public const int COPYINPUTDEVICEINFORMATIONBYINDEX_API_LATEST = 1;

		public const int COPYOUTPUTDEVICEINFORMATIONBYINDEX_API_LATEST = 1;

		public const int GETAUDIOINPUTDEVICEBYINDEX_API_LATEST = 1;

		public const int GETAUDIOINPUTDEVICESCOUNT_API_LATEST = 1;

		public const int GETAUDIOOUTPUTDEVICEBYINDEX_API_LATEST = 1;

		public const int GETAUDIOOUTPUTDEVICESCOUNT_API_LATEST = 1;

		public const int GETINPUTDEVICESCOUNT_API_LATEST = 1;

		public const int GETOUTPUTDEVICESCOUNT_API_LATEST = 1;

		public const int INPUTDEVICEINFORMATION_API_LATEST = 1;

		public const int OUTPUTDEVICEINFORMATION_API_LATEST = 1;

		public const int QUERYINPUTDEVICESINFORMATION_API_LATEST = 1;

		public const int QUERYOUTPUTDEVICESINFORMATION_API_LATEST = 1;

		public const int REGISTERPLATFORMAUDIOUSER_API_LATEST = 1;

		public const int REGISTERPLATFORMUSER_API_LATEST = 1;

		public const int SENDAUDIO_API_LATEST = 1;

		public const int SETAUDIOINPUTSETTINGS_API_LATEST = 1;

		public const int SETAUDIOOUTPUTSETTINGS_API_LATEST = 1;

		public const int SETINPUTDEVICESETTINGS_API_LATEST = 1;

		public const int SETOUTPUTDEVICESETTINGS_API_LATEST = 1;

		public const int UNREGISTERPLATFORMAUDIOUSER_API_LATEST = 1;

		public const int UNREGISTERPLATFORMUSER_API_LATEST = 1;

		public const int UPDATEPARTICIPANTVOLUME_API_LATEST = 1;

		public const int UPDATERECEIVINGVOLUME_API_LATEST = 1;

		public const int UPDATERECEIVING_API_LATEST = 1;

		public const int UPDATESENDINGVOLUME_API_LATEST = 1;

		public const int UPDATESENDING_API_LATEST = 1;

		public RTCAudioInterface()
		{
		}

		public RTCAudioInterface(IntPtr innerHandle)
		{
		}

		public ulong AddNotifyAudioBeforeRender(ref AddNotifyAudioBeforeRenderOptions options, object clientData, OnAudioBeforeRenderCallback completionDelegate)
		{
			return 0uL;
		}

		public ulong AddNotifyAudioBeforeSend(ref AddNotifyAudioBeforeSendOptions options, object clientData, OnAudioBeforeSendCallback completionDelegate)
		{
			return 0uL;
		}

		public ulong AddNotifyAudioDevicesChanged(ref AddNotifyAudioDevicesChangedOptions options, object clientData, OnAudioDevicesChangedCallback completionDelegate)
		{
			return 0uL;
		}

		public ulong AddNotifyAudioInputState(ref AddNotifyAudioInputStateOptions options, object clientData, OnAudioInputStateCallback completionDelegate)
		{
			return 0uL;
		}

		public ulong AddNotifyAudioOutputState(ref AddNotifyAudioOutputStateOptions options, object clientData, OnAudioOutputStateCallback completionDelegate)
		{
			return 0uL;
		}

		public ulong AddNotifyParticipantUpdated(ref AddNotifyParticipantUpdatedOptions options, object clientData, OnParticipantUpdatedCallback completionDelegate)
		{
			return 0uL;
		}

		public Result CopyInputDeviceInformationByIndex(ref CopyInputDeviceInformationByIndexOptions options, out InputDeviceInformation? outInputDeviceInformation)
		{
			outInputDeviceInformation = null;
			return Result.Success;
		}

		public Result CopyOutputDeviceInformationByIndex(ref CopyOutputDeviceInformationByIndexOptions options, out OutputDeviceInformation? outOutputDeviceInformation)
		{
			outOutputDeviceInformation = null;
			return Result.Success;
		}

		public AudioInputDeviceInfo? GetAudioInputDeviceByIndex(ref GetAudioInputDeviceByIndexOptions options)
		{
			return null;
		}

		public uint GetAudioInputDevicesCount(ref GetAudioInputDevicesCountOptions options)
		{
			return 0u;
		}

		public AudioOutputDeviceInfo? GetAudioOutputDeviceByIndex(ref GetAudioOutputDeviceByIndexOptions options)
		{
			return null;
		}

		public uint GetAudioOutputDevicesCount(ref GetAudioOutputDevicesCountOptions options)
		{
			return 0u;
		}

		public uint GetInputDevicesCount(ref GetInputDevicesCountOptions options)
		{
			return 0u;
		}

		public uint GetOutputDevicesCount(ref GetOutputDevicesCountOptions options)
		{
			return 0u;
		}

		public void QueryInputDevicesInformation(ref QueryInputDevicesInformationOptions options, object clientData, OnQueryInputDevicesInformationCallback completionDelegate)
		{
		}

		public void QueryOutputDevicesInformation(ref QueryOutputDevicesInformationOptions options, object clientData, OnQueryOutputDevicesInformationCallback completionDelegate)
		{
		}

		public Result RegisterPlatformAudioUser(ref RegisterPlatformAudioUserOptions options)
		{
			return Result.Success;
		}

		public void RegisterPlatformUser(ref RegisterPlatformUserOptions options, object clientData, OnRegisterPlatformUserCallback completionDelegate)
		{
		}

		public void RemoveNotifyAudioBeforeRender(ulong notificationId)
		{
		}

		public void RemoveNotifyAudioBeforeSend(ulong notificationId)
		{
		}

		public void RemoveNotifyAudioDevicesChanged(ulong notificationId)
		{
		}

		public void RemoveNotifyAudioInputState(ulong notificationId)
		{
		}

		public void RemoveNotifyAudioOutputState(ulong notificationId)
		{
		}

		public void RemoveNotifyParticipantUpdated(ulong notificationId)
		{
		}

		public Result SendAudio(ref SendAudioOptions options)
		{
			return Result.Success;
		}

		public Result SetAudioInputSettings(ref SetAudioInputSettingsOptions options)
		{
			return Result.Success;
		}

		public Result SetAudioOutputSettings(ref SetAudioOutputSettingsOptions options)
		{
			return Result.Success;
		}

		public void SetInputDeviceSettings(ref SetInputDeviceSettingsOptions options, object clientData, OnSetInputDeviceSettingsCallback completionDelegate)
		{
		}

		public void SetOutputDeviceSettings(ref SetOutputDeviceSettingsOptions options, object clientData, OnSetOutputDeviceSettingsCallback completionDelegate)
		{
		}

		public Result UnregisterPlatformAudioUser(ref UnregisterPlatformAudioUserOptions options)
		{
			return Result.Success;
		}

		public void UnregisterPlatformUser(ref UnregisterPlatformUserOptions options, object clientData, OnUnregisterPlatformUserCallback completionDelegate)
		{
		}

		public void UpdateParticipantVolume(ref UpdateParticipantVolumeOptions options, object clientData, OnUpdateParticipantVolumeCallback completionDelegate)
		{
		}

		public void UpdateReceiving(ref UpdateReceivingOptions options, object clientData, OnUpdateReceivingCallback completionDelegate)
		{
		}

		public void UpdateReceivingVolume(ref UpdateReceivingVolumeOptions options, object clientData, OnUpdateReceivingVolumeCallback completionDelegate)
		{
		}

		public void UpdateSending(ref UpdateSendingOptions options, object clientData, OnUpdateSendingCallback completionDelegate)
		{
		}

		public void UpdateSendingVolume(ref UpdateSendingVolumeOptions options, object clientData, OnUpdateSendingVolumeCallback completionDelegate)
		{
		}
	}
}
