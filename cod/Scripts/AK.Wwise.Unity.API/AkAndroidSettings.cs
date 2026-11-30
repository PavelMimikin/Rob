using System;
using UnityEngine;

public class AkAndroidSettings : AkWwiseInitializationSettings.PlatformSettings
{
	[Serializable]
	public class PlatformAdvancedSettings : AkCommonAdvancedSettings
	{
		public enum AudioAPI
		{
			AndroidAudio = 1,
			OpenSL_ES = 2
		}

		public enum SpatializerAPI
		{
			DolbyAtmos = 0x100,
			AndroidSpatializer = 0x200
		}

		public enum AudioPath
		{
			Legacy = 0,
			LowLatency = 1,
			Exclusive = 2
		}

		[Tooltip("Main audio API to allow using for audio output. Leave set to \"Everything\" to let the sink decide the best audio API for the device.")]
		[AkEnumFlag(typeof(AudioAPI))]
		public AudioAPI m_AudioAPI;

		[Tooltip("Spatializer API to allow using for 3D audio support. Note that Android Spatializer has noticeable latency issues. Disabling all spatializer APIs will effectively disable 3D audio.")]
		[AkEnumFlag(typeof(SpatializerAPI))]
		public SpatializerAPI m_SpatializerAPI;

		[Tooltip("Which audio path to use. Legacy gives best compatibility with the widest range of devices but noticeably high latency. Exclusive has best latency but has several drawbacks and bad compatibility. LowLatency is a good balance between the two.")]
		public AudioPath m_AudioPath;

		[Tooltip("Enable system-level verbose logging for the Wwise sink. Useful for troubleshooting audio output problems on some devices.")]
		public bool m_VerboseSink;

		public override void CopyTo(AkPlatformInitSettings settings)
		{
		}
	}

	[HideInInspector]
	public AkCommonUserSettings UserSettings;

	[HideInInspector]
	public PlatformAdvancedSettings AdvancedSettings;

	[HideInInspector]
	public AkCommonCommSettings CommsSettings;

	protected override AkCommonUserSettings GetUserSettings()
	{
		return null;
	}

	protected override AkCommonAdvancedSettings GetAdvancedSettings()
	{
		return null;
	}

	protected override AkCommonCommSettings GetCommsSettings()
	{
		return null;
	}
}
