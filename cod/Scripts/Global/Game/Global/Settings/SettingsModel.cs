using System;
using System.Runtime.CompilerServices;
using Game.Common;
using Game.Global.Chat;
using Game.Global.PlayerPrefsFile;
using Game.Global.Settings.BattleAssistance;
using Game.Global.Settings.PerformanceInfo;
using Game.Global.Settings.Tutorial;
using Game.Global.Settings.VoiceChat;
using Models.Models.PrimitiveModel;

namespace Game.Global.Settings
{
	public class SettingsModel : SerializedModel<SettingsData>
	{
		[CompilerGenerated]
		private readonly IPrimitiveModel<float> _003CSoundVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003CSoundOutputDevice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<float> _003CGameMusicVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<SettingsQualityDescription> _003CSettingsQuality_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003CLocaleSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<SoundLocalizationDescription> _003CSoundLocalization_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CKeyMarker3DInHudSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<float> _003CRadioVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<float> _003CVoicesVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<float> _003CEffectsVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CKeepAudioPlayingOnFocusLoss_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<float> _003CSensitivityVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<float> _003CSensitivityAimVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHoldSprint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHoldAim_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CUseAutoRepeat_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHoldCrouch_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CInvertMouseY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CCloseInfoDialogOnCameraMove_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CHelicopterInputSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CSoundIndications_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<AntialiasingDescription> _003CAntiAliasingModeSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<float> _003CRenderScaleSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<ShadowQualityPresetDescription> _003CCastShadowsSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CAdditionalLightsSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CAdditionalCastShadowsSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CPostProcessingSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CVSyncSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CFrameRateSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CDepthOfField_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<float> _003CLODBiasSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CLODCrossFade_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHDRSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHbaoSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<GrassQualityPresetDescription> _003CGrassSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<GrassVisibleDistanceDescription> _003CGrassVisibleDistanceFactorSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<WaterQualityPresetDescription> _003CWaterSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CScreenSpaceReflectionSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CAutoExposureSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CMotionBlurSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CUIBlurSetting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<RenderersCullingPresetDescription> _003CRenderersCullingPreset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CAnisotropicFiltering_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CStreamingMipmapsMemoryBudget_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CGlobalTextureMipmapLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CFullScreen_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003CResolution_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CGeneralChatDuplicationOption_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CSystemDuplication_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CClanDuplication_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CPartyDuplication_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CBattleDuplication_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CBadWordFilter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CShowMiniChat_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CPlaySoundWhenNewMessageArrived_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CShowHudNotificationWhenNewMessageArrived_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CStreamerModeSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CStreamerSoftware_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003CStreamerSoftwareIp_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003CStreamerSoftwarePort_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003CStreamerSoftwareSecret_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003CStreamerSoftwareSourceName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CVoiceChatMode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<float> _003CVoiceChatOutputVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<float> _003CVoiceChatInputVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003CVoiceChatInputDevice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CVoiceChatEchoCancellation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CVoiceChatNoiseSuppression_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CVoiceChatAutoGain_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CAutoApplyEnterToLocationInvite_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CAutoApplyBecomeRobberInvite_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CAutoApplyPoliceReinforcementInvite_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CPrivateChatAvailable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CFriendRequests_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CInvitationsToTheGroup_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CInvitationsToTheClan_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CShowKillLogs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CPerformanceInfoSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CPerformanceInfoFps_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CPerformanceInfoPing_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CPerformanceInfoPacketLoss_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CPerformanceNetStats_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CPerformanceNetGraph_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CTutorialInfoHints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CTutorialPresentationDialog_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CAimAssistEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CBattleAssistanceLawless_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CAutoFireEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CAutoAimEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003CControls_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CVehicleAimPointEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CAimPointKickEnabled_003Ek__BackingField;

		public IPrimitiveModel<float> SoundVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CSoundVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<string> SoundOutputDevice
		{
			[CompilerGenerated]
			get
			{
				return _003CSoundOutputDevice_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<float> GameMusicVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CGameMusicVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<SettingsQualityDescription> SettingsQuality
		{
			[CompilerGenerated]
			get
			{
				return _003CSettingsQuality_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<string> LocaleSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CLocaleSettings_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<SoundLocalizationDescription> SoundLocalization
		{
			[CompilerGenerated]
			get
			{
				return _003CSoundLocalization_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> KeyMarker3DInHudSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CKeyMarker3DInHudSettings_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<float> RadioVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CRadioVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<float> VoicesVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CVoicesVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<float> EffectsVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CEffectsVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> KeepAudioPlayingOnFocusLoss
		{
			[CompilerGenerated]
			get
			{
				return _003CKeepAudioPlayingOnFocusLoss_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<float> SensitivityVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CSensitivityVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<float> SensitivityAimVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CSensitivityAimVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> HoldSprint
		{
			[CompilerGenerated]
			get
			{
				return _003CHoldSprint_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> HoldAim
		{
			[CompilerGenerated]
			get
			{
				return _003CHoldAim_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> UseAutoRepeat
		{
			[CompilerGenerated]
			get
			{
				return _003CUseAutoRepeat_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> HoldCrouch
		{
			[CompilerGenerated]
			get
			{
				return _003CHoldCrouch_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> InvertMouseY
		{
			[CompilerGenerated]
			get
			{
				return _003CInvertMouseY_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> CloseInfoDialogOnCameraMove
		{
			[CompilerGenerated]
			get
			{
				return _003CCloseInfoDialogOnCameraMove_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> HelicopterInputSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterInputSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> SoundIndications
		{
			[CompilerGenerated]
			get
			{
				return _003CSoundIndications_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<AntialiasingDescription> AntiAliasingModeSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CAntiAliasingModeSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<float> RenderScaleSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CRenderScaleSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<ShadowQualityPresetDescription> CastShadowsSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CCastShadowsSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> AdditionalLightsSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalLightsSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> AdditionalCastShadowsSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalCastShadowsSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> PostProcessingSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CPostProcessingSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> VSyncSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CVSyncSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> FrameRateSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CFrameRateSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> DepthOfField
		{
			[CompilerGenerated]
			get
			{
				return _003CDepthOfField_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<float> LODBiasSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CLODBiasSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> LODCrossFade
		{
			[CompilerGenerated]
			get
			{
				return _003CLODCrossFade_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> HDRSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CHDRSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> HbaoSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CHbaoSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<GrassQualityPresetDescription> GrassSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CGrassSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<GrassVisibleDistanceDescription> GrassVisibleDistanceFactorSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CGrassVisibleDistanceFactorSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<WaterQualityPresetDescription> WaterSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CWaterSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> ScreenSpaceReflectionSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CScreenSpaceReflectionSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> AutoExposureSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoExposureSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> MotionBlurSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CMotionBlurSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> UIBlurSetting
		{
			[CompilerGenerated]
			get
			{
				return _003CUIBlurSetting_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<RenderersCullingPresetDescription> RenderersCullingPreset
		{
			[CompilerGenerated]
			get
			{
				return _003CRenderersCullingPreset_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> AnisotropicFiltering
		{
			[CompilerGenerated]
			get
			{
				return _003CAnisotropicFiltering_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> StreamingMipmapsMemoryBudget
		{
			[CompilerGenerated]
			get
			{
				return _003CStreamingMipmapsMemoryBudget_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> GlobalTextureMipmapLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CGlobalTextureMipmapLimit_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> FullScreen
		{
			[CompilerGenerated]
			get
			{
				return _003CFullScreen_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<string> Resolution
		{
			[CompilerGenerated]
			get
			{
				return _003CResolution_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> GeneralChatDuplicationOption
		{
			[CompilerGenerated]
			get
			{
				return _003CGeneralChatDuplicationOption_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> SystemDuplication
		{
			[CompilerGenerated]
			get
			{
				return _003CSystemDuplication_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> ClanDuplication
		{
			[CompilerGenerated]
			get
			{
				return _003CClanDuplication_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> PartyDuplication
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyDuplication_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> BattleDuplication
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleDuplication_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> BadWordFilter
		{
			[CompilerGenerated]
			get
			{
				return _003CBadWordFilter_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> ShowMiniChat
		{
			[CompilerGenerated]
			get
			{
				return _003CShowMiniChat_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> PlaySoundWhenNewMessageArrived
		{
			[CompilerGenerated]
			get
			{
				return _003CPlaySoundWhenNewMessageArrived_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> ShowHudNotificationWhenNewMessageArrived
		{
			[CompilerGenerated]
			get
			{
				return _003CShowHudNotificationWhenNewMessageArrived_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> StreamerModeSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CStreamerModeSettings_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> StreamerSoftware
		{
			[CompilerGenerated]
			get
			{
				return _003CStreamerSoftware_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<string> StreamerSoftwareIp
		{
			[CompilerGenerated]
			get
			{
				return _003CStreamerSoftwareIp_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<string> StreamerSoftwarePort
		{
			[CompilerGenerated]
			get
			{
				return _003CStreamerSoftwarePort_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<string> StreamerSoftwareSecret
		{
			[CompilerGenerated]
			get
			{
				return _003CStreamerSoftwareSecret_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<string> StreamerSoftwareSourceName
		{
			[CompilerGenerated]
			get
			{
				return _003CStreamerSoftwareSourceName_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> VoiceChatMode
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatMode_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<float> VoiceChatOutputVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatOutputVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<float> VoiceChatInputVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatInputVolume_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<string> VoiceChatInputDevice
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatInputDevice_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> VoiceChatEchoCancellation
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatEchoCancellation_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> VoiceChatNoiseSuppression
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatNoiseSuppression_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> VoiceChatAutoGain
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatAutoGain_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> AutoApplyEnterToLocationInvite
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoApplyEnterToLocationInvite_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> AutoApplyBecomeRobberInvite
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoApplyBecomeRobberInvite_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> AutoApplyPoliceReinforcementInvite
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoApplyPoliceReinforcementInvite_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> PrivateChatAvailable
		{
			[CompilerGenerated]
			get
			{
				return _003CPrivateChatAvailable_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> FriendRequests
		{
			[CompilerGenerated]
			get
			{
				return _003CFriendRequests_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> InvitationsToTheGroup
		{
			[CompilerGenerated]
			get
			{
				return _003CInvitationsToTheGroup_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> InvitationsToTheClan
		{
			[CompilerGenerated]
			get
			{
				return _003CInvitationsToTheClan_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> ShowKillLogs
		{
			[CompilerGenerated]
			get
			{
				return _003CShowKillLogs_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> PerformanceInfoSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceInfoSettings_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> PerformanceInfoFps
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceInfoFps_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> PerformanceInfoPing
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceInfoPing_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> PerformanceInfoPacketLoss
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceInfoPacketLoss_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> PerformanceNetStats
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceNetStats_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> PerformanceNetGraph
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceNetGraph_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> TutorialInfoHints
		{
			[CompilerGenerated]
			get
			{
				return _003CTutorialInfoHints_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> TutorialPresentationDialog
		{
			[CompilerGenerated]
			get
			{
				return _003CTutorialPresentationDialog_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> AimAssistEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CAimAssistEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> BattleAssistanceLawless
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleAssistanceLawless_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> AutoFireEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoFireEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> AutoAimEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoAimEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<string> Controls
		{
			[CompilerGenerated]
			get
			{
				return _003CControls_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> VehicleAimPointEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleAimPointEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> AimPointKickEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CAimPointKickEnabled_003Ek__BackingField;
			}
		}

		private SettingsModel()
			: base((Func<SettingsData>)null)
		{
		}

		public SettingsModel(SettingsQualityDescription defaultQuality, SettingsPreset settingsPreset, ResolutionViewDescription resolutionViewDescription)
			: base((Func<SettingsData>)null)
		{
		}

		public SettingsModel(SettingsQualityDescription defaultQuality, string defaultLocale, SoundLocalizationDescription defaultSoundLocalization, SettingsPreset settingsPreset, ResolutionViewDescription resolutionViewDescription)
			: base((Func<SettingsData>)null)
		{
		}

		private void InitializeGameSettings(GameSettingsPreset gameSettingsPreset, string defaultLocale, SoundLocalizationDescription defaultSoundLocalization)
		{
		}

		private void InitializeChatSettings(ChatSettingsPreset chatPreset)
		{
		}

		private void InitializeVoiceChatSettings(VoiceChatSettingsPreset voiceChatPreset)
		{
		}

		private void InitializePerformanceInfoSettings(PerformanceInfoSettingsPreset performanceInfoSettings)
		{
		}

		private void InitializeTutorialSettings(TutorialSettingsPreset tutorialPreset)
		{
		}

		private void InitializeBattleAssistanceSettings(BattleAssistanceSettingsPreset battleAssistanceSettingsPreset)
		{
		}

		private void InitializeControlSettings()
		{
		}

		private void InitializeGraphicsSettings(SettingsQualityDescription settingQuality, SettingsPreset settingsPreset, ResolutionViewDescription resolutionViewDescription)
		{
		}
	}
}
