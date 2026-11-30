using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Game.Global.Settings
{
	public class SettingsData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CSoundOutputDevice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CSoundVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CGameMusicVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SettingsQualityDescription> _003CSettingsQuality_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CLocaleSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SoundLocalizationDescription> _003CSoundLocalization_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CKeyMarker3DInHudSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CRadioVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CVoicesVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CEffectsVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CKeepAudioPlayingOnFocusLoss_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CSensitivityVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CSensitivityAimVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHoldSprint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHoldAim_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CUseAutoRepeat_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHoldCrouch_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CInvertMouseY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CCloseInfoDialogOnCameraMove_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CHelicopterInputSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CSoundIndications_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<AntialiasingDescription> _003CAntiAliasingModeIdSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CRenderScaleSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ShadowQualityPresetDescription> _003CCastShadowsSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CAdditionalLightsSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CAdditionalCastShadowsSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CPostProcessingSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CVSyncSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CFrameRateSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CDepthOfField_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CLODBiasSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CLODCrossFade_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHDRSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHbaoSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<GrassQualityPresetDescription> _003CGrassSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<GrassVisibleDistanceDescription> _003CGrassVisibleDistanceFactorSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<WaterQualityPresetDescription> _003CWaterSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CScreenSpaceReflectionSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CAutoExposureSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CMotionBlurSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CUIBlurSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<RenderersCullingPresetDescription> _003CRenderersCullingPreset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CAnisotropicFiltering_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CStreamingMipmapsMemoryBudget_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CGlobalTextureMipmapLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CFullScreen_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CResolution_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CGeneralChatDuplicationOption_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CSystemDuplication_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CClanDuplication_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CPartyDuplication_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CBattleDuplication_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CBadWordFilter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CShowMiniChat_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CPlaySoundWhenNewMessageArrived_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CShowHudNotificationWhenNewMessageArrived_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CStreamerModeSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CStreamerSoftware_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CStreamerSoftwareIp_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CStreamerSoftwarePort_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CStreamerSoftwareSecret_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CStreamerSoftwareSourceName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CVoiceChatMode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CVoiceChatOutputVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CVoiceChatInputVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CVoiceChatInputDevice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CVoiceChatEchoCancellation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CVoiceChatNoiseSuppression_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CVoiceChatAutoGain_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CAutoApplyEnterToLocationInvite_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CAutoApplyBecomeRobberInvite_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CAutoApplyPoliceReinforcementInvite_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CPrivateChatAvailable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CFriendRequests_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CInvitationsToTheGroup_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CInvitationsToTheClan_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CShowKillLogs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CPerformanceInfoSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CPerformanceInfoFps_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CPerformanceInfoPing_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CPerformanceInfoPacketLoss_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CPerformanceNetStats_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CPerformanceNetGraph_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CTutorialInfoHints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CTutorialPresentationDialog_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CAimAssistEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CBattleAssistanceLawless_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CAutoFireEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CAutoAimEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CControls_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CVehicleAimPointEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CAimPointKickEnabled_003Ek__BackingField;

		public IPrimitiveData<string> SoundOutputDevice
		{
			[CompilerGenerated]
			get
			{
				return _003CSoundOutputDevice_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> SoundVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CSoundVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> GameMusicVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CGameMusicVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SettingsQualityDescription> SettingsQuality
		{
			[CompilerGenerated]
			get
			{
				return _003CSettingsQuality_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> LocaleSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CLocaleSettings_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SoundLocalizationDescription> SoundLocalization
		{
			[CompilerGenerated]
			get
			{
				return _003CSoundLocalization_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> KeyMarker3DInHudSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CKeyMarker3DInHudSettings_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> RadioVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CRadioVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> VoicesVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CVoicesVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> EffectsVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CEffectsVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> KeepAudioPlayingOnFocusLoss
		{
			[CompilerGenerated]
			get
			{
				return _003CKeepAudioPlayingOnFocusLoss_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> SensitivityVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CSensitivityVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> SensitivityAimVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CSensitivityAimVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HoldSprint
		{
			[CompilerGenerated]
			get
			{
				return _003CHoldSprint_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HoldAim
		{
			[CompilerGenerated]
			get
			{
				return _003CHoldAim_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> UseAutoRepeat
		{
			[CompilerGenerated]
			get
			{
				return _003CUseAutoRepeat_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HoldCrouch
		{
			[CompilerGenerated]
			get
			{
				return _003CHoldCrouch_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> InvertMouseY
		{
			[CompilerGenerated]
			get
			{
				return _003CInvertMouseY_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> CloseInfoDialogOnCameraMove
		{
			[CompilerGenerated]
			get
			{
				return _003CCloseInfoDialogOnCameraMove_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> HelicopterInputSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterInputSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> SoundIndications
		{
			[CompilerGenerated]
			get
			{
				return _003CSoundIndications_003Ek__BackingField;
			}
		}

		public IPrimitiveData<AntialiasingDescription> AntiAliasingModeIdSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CAntiAliasingModeIdSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> RenderScaleSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CRenderScaleSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ShadowQualityPresetDescription> CastShadowsSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CCastShadowsSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> AdditionalLightsSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalLightsSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> AdditionalCastShadowsSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalCastShadowsSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> PostProcessingSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CPostProcessingSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> VSyncSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CVSyncSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> FrameRateSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CFrameRateSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> DepthOfField
		{
			[CompilerGenerated]
			get
			{
				return _003CDepthOfField_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> LODBiasSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CLODBiasSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> LODCrossFade
		{
			[CompilerGenerated]
			get
			{
				return _003CLODCrossFade_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HDRSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CHDRSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HbaoSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CHbaoSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<GrassQualityPresetDescription> GrassSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CGrassSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<GrassVisibleDistanceDescription> GrassVisibleDistanceFactorSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CGrassVisibleDistanceFactorSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<WaterQualityPresetDescription> WaterSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CWaterSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> ScreenSpaceReflectionSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CScreenSpaceReflectionSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> AutoExposureSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoExposureSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> MotionBlurSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CMotionBlurSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> UIBlurSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CUIBlurSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<RenderersCullingPresetDescription> RenderersCullingPreset
		{
			[CompilerGenerated]
			get
			{
				return _003CRenderersCullingPreset_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> AnisotropicFiltering
		{
			[CompilerGenerated]
			get
			{
				return _003CAnisotropicFiltering_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> StreamingMipmapsMemoryBudget
		{
			[CompilerGenerated]
			get
			{
				return _003CStreamingMipmapsMemoryBudget_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> GlobalTextureMipmapLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CGlobalTextureMipmapLimit_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> FullScreen
		{
			[CompilerGenerated]
			get
			{
				return _003CFullScreen_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Resolution
		{
			[CompilerGenerated]
			get
			{
				return _003CResolution_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> GeneralChatDuplicationOption
		{
			[CompilerGenerated]
			get
			{
				return _003CGeneralChatDuplicationOption_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> SystemDuplication
		{
			[CompilerGenerated]
			get
			{
				return _003CSystemDuplication_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> ClanDuplication
		{
			[CompilerGenerated]
			get
			{
				return _003CClanDuplication_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> PartyDuplication
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyDuplication_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> BattleDuplication
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleDuplication_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> BadWordFilter
		{
			[CompilerGenerated]
			get
			{
				return _003CBadWordFilter_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> ShowMiniChat
		{
			[CompilerGenerated]
			get
			{
				return _003CShowMiniChat_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> PlaySoundWhenNewMessageArrived
		{
			[CompilerGenerated]
			get
			{
				return _003CPlaySoundWhenNewMessageArrived_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> ShowHudNotificationWhenNewMessageArrived
		{
			[CompilerGenerated]
			get
			{
				return _003CShowHudNotificationWhenNewMessageArrived_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> StreamerModeSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CStreamerModeSettings_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> StreamerSoftware
		{
			[CompilerGenerated]
			get
			{
				return _003CStreamerSoftware_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> StreamerSoftwareIp
		{
			[CompilerGenerated]
			get
			{
				return _003CStreamerSoftwareIp_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> StreamerSoftwarePort
		{
			[CompilerGenerated]
			get
			{
				return _003CStreamerSoftwarePort_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> StreamerSoftwareSecret
		{
			[CompilerGenerated]
			get
			{
				return _003CStreamerSoftwareSecret_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> StreamerSoftwareSourceName
		{
			[CompilerGenerated]
			get
			{
				return _003CStreamerSoftwareSourceName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> VoiceChatMode
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatMode_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> VoiceChatOutputVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatOutputVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> VoiceChatInputVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatInputVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> VoiceChatInputDevice
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatInputDevice_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> VoiceChatEchoCancellation
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatEchoCancellation_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> VoiceChatNoiseSuppression
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatNoiseSuppression_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> VoiceChatAutoGain
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatAutoGain_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> AutoApplyEnterToLocationInvite
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoApplyEnterToLocationInvite_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> AutoApplyBecomeRobberInvite
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoApplyBecomeRobberInvite_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> AutoApplyPoliceReinforcementInvite
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoApplyPoliceReinforcementInvite_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> PrivateChatAvailable
		{
			[CompilerGenerated]
			get
			{
				return _003CPrivateChatAvailable_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> FriendRequests
		{
			[CompilerGenerated]
			get
			{
				return _003CFriendRequests_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> InvitationsToTheGroup
		{
			[CompilerGenerated]
			get
			{
				return _003CInvitationsToTheGroup_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> InvitationsToTheClan
		{
			[CompilerGenerated]
			get
			{
				return _003CInvitationsToTheClan_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> ShowKillLogs
		{
			[CompilerGenerated]
			get
			{
				return _003CShowKillLogs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> PerformanceInfoSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceInfoSettings_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> PerformanceInfoFps
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceInfoFps_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> PerformanceInfoPing
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceInfoPing_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> PerformanceInfoPacketLoss
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceInfoPacketLoss_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> PerformanceNetStats
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceNetStats_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> PerformanceNetGraph
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceNetGraph_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> TutorialInfoHints
		{
			[CompilerGenerated]
			get
			{
				return _003CTutorialInfoHints_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> TutorialPresentationDialog
		{
			[CompilerGenerated]
			get
			{
				return _003CTutorialPresentationDialog_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> AimAssistEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CAimAssistEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> BattleAssistanceLawless
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleAssistanceLawless_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> AutoFireEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoFireEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> AutoAimEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoAimEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Controls
		{
			[CompilerGenerated]
			get
			{
				return _003CControls_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> VehicleAimPointEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleAimPointEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> AimPointKickEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CAimPointKickEnabled_003Ek__BackingField;
			}
		}
	}
}
