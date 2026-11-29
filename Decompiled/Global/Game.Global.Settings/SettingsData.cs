using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Game.Global.Settings;

public class SettingsData : CompositeData
{
	public IPrimitiveData<string> SoundOutputDevice { get; }

	public IPrimitiveData<float> SoundVolume { get; }

	public IPrimitiveData<float> GameMusicVolume { get; }

	public IPrimitiveData<SettingsQualityDescription> SettingsQuality { get; }

	public IPrimitiveData<string> LocaleSettings { get; }

	public IPrimitiveData<SoundLocalizationDescription> SoundLocalization { get; }

	public IPrimitiveData<bool> KeyMarker3DInHudSettings { get; }

	public IPrimitiveData<float> RadioVolume { get; }

	public IPrimitiveData<float> VoicesVolume { get; }

	public IPrimitiveData<float> EffectsVolume { get; }

	public IPrimitiveData<bool> KeepAudioPlayingOnFocusLoss { get; }

	public IPrimitiveData<float> SensitivityVolume { get; }

	public IPrimitiveData<float> SensitivityAimVolume { get; }

	public IPrimitiveData<bool> HoldSprint { get; }

	public IPrimitiveData<bool> HoldAim { get; }

	public IPrimitiveData<bool> UseAutoRepeat { get; }

	public IPrimitiveData<bool> HoldCrouch { get; }

	public IPrimitiveData<bool> InvertMouseY { get; }

	public IPrimitiveData<bool> CloseInfoDialogOnCameraMove { get; }

	public IPrimitiveData<int> HelicopterInputSetting { get; }

	public IPrimitiveData<bool> SoundIndications { get; }

	public IPrimitiveData<AntialiasingDescription> AntiAliasingModeIdSetting { get; }

	public IPrimitiveData<float> RenderScaleSetting { get; }

	public IPrimitiveData<ShadowQualityPresetDescription> CastShadowsSetting { get; }

	public IPrimitiveData<bool> AdditionalLightsSetting { get; }

	public IPrimitiveData<bool> AdditionalCastShadowsSetting { get; }

	public IPrimitiveData<bool> PostProcessingSetting { get; }

	public IPrimitiveData<bool> VSyncSetting { get; }

	public IPrimitiveData<int> FrameRateSetting { get; }

	public IPrimitiveData<bool> DepthOfField { get; }

	public IPrimitiveData<float> LODBiasSetting { get; }

	public IPrimitiveData<bool> LODCrossFade { get; }

	public IPrimitiveData<bool> HDRSetting { get; }

	public IPrimitiveData<bool> HbaoSetting { get; }

	public IPrimitiveData<GrassQualityPresetDescription> GrassSetting { get; }

	public IPrimitiveData<GrassVisibleDistanceDescription> GrassVisibleDistanceFactorSetting { get; }

	public IPrimitiveData<WaterQualityPresetDescription> WaterSetting { get; }

	public IPrimitiveData<bool> ScreenSpaceReflectionSetting { get; }

	public IPrimitiveData<bool> AutoExposureSetting { get; }

	public IPrimitiveData<bool> MotionBlurSetting { get; }

	public IPrimitiveData<bool> UIBlurSetting { get; }

	public IPrimitiveData<RenderersCullingPresetDescription> RenderersCullingPreset { get; }

	public IPrimitiveData<int> AnisotropicFiltering { get; }

	public IPrimitiveData<int> StreamingMipmapsMemoryBudget { get; }

	public IPrimitiveData<int> GlobalTextureMipmapLimit { get; }

	public IPrimitiveData<bool> FullScreen { get; }

	public IPrimitiveData<string> Resolution { get; }

	public IPrimitiveData<int> GeneralChatDuplicationOption { get; }

	public IPrimitiveData<bool> SystemDuplication { get; }

	public IPrimitiveData<bool> ClanDuplication { get; }

	public IPrimitiveData<bool> PartyDuplication { get; }

	public IPrimitiveData<bool> BattleDuplication { get; }

	public IPrimitiveData<bool> BadWordFilter { get; }

	public IPrimitiveData<bool> ShowMiniChat { get; }

	public IPrimitiveData<bool> PlaySoundWhenNewMessageArrived { get; }

	public IPrimitiveData<bool> ShowHudNotificationWhenNewMessageArrived { get; }

	public IPrimitiveData<bool> StreamerModeSettings { get; }

	public IPrimitiveData<int> StreamerSoftware { get; }

	public IPrimitiveData<string> StreamerSoftwareIp { get; }

	public IPrimitiveData<string> StreamerSoftwarePort { get; }

	public IPrimitiveData<string> StreamerSoftwareSecret { get; }

	public IPrimitiveData<string> StreamerSoftwareSourceName { get; }

	public IPrimitiveData<int> VoiceChatMode { get; }

	public IPrimitiveData<float> VoiceChatOutputVolume { get; }

	public IPrimitiveData<float> VoiceChatInputVolume { get; }

	public IPrimitiveData<string> VoiceChatInputDevice { get; }

	public IPrimitiveData<bool> VoiceChatEchoCancellation { get; }

	public IPrimitiveData<bool> VoiceChatNoiseSuppression { get; }

	public IPrimitiveData<bool> VoiceChatAutoGain { get; }

	public IPrimitiveData<bool> AutoApplyEnterToLocationInvite { get; }

	public IPrimitiveData<bool> AutoApplyBecomeRobberInvite { get; }

	public IPrimitiveData<bool> AutoApplyPoliceReinforcementInvite { get; }

	public IPrimitiveData<int> PrivateChatAvailable { get; }

	public IPrimitiveData<int> FriendRequests { get; }

	public IPrimitiveData<int> InvitationsToTheGroup { get; }

	public IPrimitiveData<int> InvitationsToTheClan { get; }

	public IPrimitiveData<bool> ShowKillLogs { get; }

	public IPrimitiveData<int> PerformanceInfoSettings { get; }

	public IPrimitiveData<bool> PerformanceInfoFps { get; }

	public IPrimitiveData<bool> PerformanceInfoPing { get; }

	public IPrimitiveData<bool> PerformanceInfoPacketLoss { get; }

	public IPrimitiveData<bool> PerformanceNetStats { get; }

	public IPrimitiveData<bool> PerformanceNetGraph { get; }

	public IPrimitiveData<bool> TutorialInfoHints { get; }

	public IPrimitiveData<bool> TutorialPresentationDialog { get; }

	public IPrimitiveData<bool> AimAssistEnabled { get; }

	public IPrimitiveData<bool> BattleAssistanceLawless { get; }

	public IPrimitiveData<bool> AutoFireEnabled { get; }

	public IPrimitiveData<bool> AutoAimEnabled { get; }

	public IPrimitiveData<string> Controls { get; }

	public IPrimitiveData<bool> VehicleAimPointEnabled { get; }

	public IPrimitiveData<bool> AimPointKickEnabled { get; }
}
