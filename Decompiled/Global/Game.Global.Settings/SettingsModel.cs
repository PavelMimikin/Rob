using System;
using Game.Common;
using Game.Global.Chat;
using Game.Global.PlayerPrefsFile;
using Game.Global.Settings.BattleAssistance;
using Game.Global.Settings.PerformanceInfo;
using Game.Global.Settings.Tutorial;
using Game.Global.Settings.VoiceChat;
using Models.Models.PrimitiveModel;

namespace Game.Global.Settings;

public class SettingsModel : SerializedModel<SettingsData>
{
	public IPrimitiveModel<float> SoundVolume { get; }

	public IPrimitiveModel<string> SoundOutputDevice { get; }

	public IPrimitiveModel<float> GameMusicVolume { get; }

	public IPrimitiveModel<SettingsQualityDescription> SettingsQuality { get; }

	public IPrimitiveModel<string> LocaleSettings { get; }

	public IPrimitiveModel<SoundLocalizationDescription> SoundLocalization { get; }

	public IPrimitiveModel<bool> KeyMarker3DInHudSettings { get; }

	public IPrimitiveModel<float> RadioVolume { get; }

	public IPrimitiveModel<float> VoicesVolume { get; }

	public IPrimitiveModel<float> EffectsVolume { get; }

	public IPrimitiveModel<bool> KeepAudioPlayingOnFocusLoss { get; }

	public IPrimitiveModel<float> SensitivityVolume { get; }

	public IPrimitiveModel<float> SensitivityAimVolume { get; }

	public IPrimitiveModel<bool> HoldSprint { get; }

	public IPrimitiveModel<bool> HoldAim { get; }

	public IPrimitiveModel<bool> UseAutoRepeat { get; }

	public IPrimitiveModel<bool> HoldCrouch { get; }

	public IPrimitiveModel<bool> InvertMouseY { get; }

	public IPrimitiveModel<bool> CloseInfoDialogOnCameraMove { get; }

	public IPrimitiveModel<int> HelicopterInputSetting { get; }

	public IPrimitiveModel<bool> SoundIndications { get; }

	public IPrimitiveModel<AntialiasingDescription> AntiAliasingModeSetting { get; }

	public IPrimitiveModel<float> RenderScaleSetting { get; }

	public IPrimitiveModel<ShadowQualityPresetDescription> CastShadowsSetting { get; }

	public IPrimitiveModel<bool> AdditionalLightsSetting { get; }

	public IPrimitiveModel<bool> AdditionalCastShadowsSetting { get; }

	public IPrimitiveModel<bool> PostProcessingSetting { get; }

	public IPrimitiveModel<bool> VSyncSetting { get; }

	public IPrimitiveModel<int> FrameRateSetting { get; }

	public IPrimitiveModel<bool> DepthOfField { get; }

	public IPrimitiveModel<float> LODBiasSetting { get; }

	public IPrimitiveModel<bool> LODCrossFade { get; }

	public IPrimitiveModel<bool> HDRSetting { get; }

	public IPrimitiveModel<bool> HbaoSetting { get; }

	public IPrimitiveModel<GrassQualityPresetDescription> GrassSetting { get; }

	public IPrimitiveModel<GrassVisibleDistanceDescription> GrassVisibleDistanceFactorSetting { get; }

	public IPrimitiveModel<WaterQualityPresetDescription> WaterSetting { get; }

	public IPrimitiveModel<bool> ScreenSpaceReflectionSetting { get; }

	public IPrimitiveModel<bool> AutoExposureSetting { get; }

	public IPrimitiveModel<bool> MotionBlurSetting { get; }

	public IPrimitiveModel<bool> UIBlurSetting { get; }

	public IPrimitiveModel<RenderersCullingPresetDescription> RenderersCullingPreset { get; }

	public IPrimitiveModel<int> AnisotropicFiltering { get; }

	public IPrimitiveModel<int> StreamingMipmapsMemoryBudget { get; }

	public IPrimitiveModel<int> GlobalTextureMipmapLimit { get; }

	public IPrimitiveModel<bool> FullScreen { get; }

	public IPrimitiveModel<string> Resolution { get; }

	public IPrimitiveModel<int> GeneralChatDuplicationOption { get; }

	public IPrimitiveModel<bool> SystemDuplication { get; }

	public IPrimitiveModel<bool> ClanDuplication { get; }

	public IPrimitiveModel<bool> PartyDuplication { get; }

	public IPrimitiveModel<bool> BattleDuplication { get; }

	public IPrimitiveModel<bool> BadWordFilter { get; }

	public IPrimitiveModel<bool> ShowMiniChat { get; }

	public IPrimitiveModel<bool> PlaySoundWhenNewMessageArrived { get; }

	public IPrimitiveModel<bool> ShowHudNotificationWhenNewMessageArrived { get; }

	public IPrimitiveModel<bool> StreamerModeSettings { get; }

	public IPrimitiveModel<int> StreamerSoftware { get; }

	public IPrimitiveModel<string> StreamerSoftwareIp { get; }

	public IPrimitiveModel<string> StreamerSoftwarePort { get; }

	public IPrimitiveModel<string> StreamerSoftwareSecret { get; }

	public IPrimitiveModel<string> StreamerSoftwareSourceName { get; }

	public IPrimitiveModel<int> VoiceChatMode { get; }

	public IPrimitiveModel<float> VoiceChatOutputVolume { get; }

	public IPrimitiveModel<float> VoiceChatInputVolume { get; }

	public IPrimitiveModel<string> VoiceChatInputDevice { get; }

	public IPrimitiveModel<bool> VoiceChatEchoCancellation { get; }

	public IPrimitiveModel<bool> VoiceChatNoiseSuppression { get; }

	public IPrimitiveModel<bool> VoiceChatAutoGain { get; }

	public IPrimitiveModel<bool> AutoApplyEnterToLocationInvite { get; }

	public IPrimitiveModel<bool> AutoApplyBecomeRobberInvite { get; }

	public IPrimitiveModel<bool> AutoApplyPoliceReinforcementInvite { get; }

	public IPrimitiveModel<int> PrivateChatAvailable { get; }

	public IPrimitiveModel<int> FriendRequests { get; }

	public IPrimitiveModel<int> InvitationsToTheGroup { get; }

	public IPrimitiveModel<int> InvitationsToTheClan { get; }

	public IPrimitiveModel<bool> ShowKillLogs { get; }

	public IPrimitiveModel<int> PerformanceInfoSettings { get; }

	public IPrimitiveModel<bool> PerformanceInfoFps { get; }

	public IPrimitiveModel<bool> PerformanceInfoPing { get; }

	public IPrimitiveModel<bool> PerformanceInfoPacketLoss { get; }

	public IPrimitiveModel<bool> PerformanceNetStats { get; }

	public IPrimitiveModel<bool> PerformanceNetGraph { get; }

	public IPrimitiveModel<bool> TutorialInfoHints { get; }

	public IPrimitiveModel<bool> TutorialPresentationDialog { get; }

	public IPrimitiveModel<bool> AimAssistEnabled { get; }

	public IPrimitiveModel<bool> BattleAssistanceLawless { get; }

	public IPrimitiveModel<bool> AutoFireEnabled { get; }

	public IPrimitiveModel<bool> AutoAimEnabled { get; }

	public IPrimitiveModel<string> Controls { get; }

	public IPrimitiveModel<bool> VehicleAimPointEnabled { get; }

	public IPrimitiveModel<bool> AimPointKickEnabled { get; }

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
