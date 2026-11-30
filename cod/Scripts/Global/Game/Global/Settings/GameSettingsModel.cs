using Game.Global.Chat;
using Game.Global.Settings.PerformanceInfo;
using Game.Global.Settings.StreamerMode;
using Game.Global.Settings.VoiceChat;
using Game.Global.Social;
using UnityEngine;

namespace Game.Global.Settings
{
	public class GameSettingsModel : CompositeChangeBuffer
	{
		public IChangeBufferValue<string> Localization { get; set; }

		public IChangeBufferValue<SoundLocalizationDescription> SoundLocalization { get; set; }

		public IChangeBufferValue<bool> KeyMarker3dInHud { get; set; }

		public IChangeBufferValue<float> Sensitivity { get; set; }

		public IChangeBufferValue<float> SensitivityAim { get; set; }

		public IChangeBufferValue<bool> CrouchHolding { get; set; }

		public IChangeBufferValue<bool> InvertMouseY { get; set; }

		public IChangeBufferValue<bool> SprintHolding { get; set; }

		public IChangeBufferValue<bool> AimHolding { get; set; }

		public IChangeBufferValue<bool> UseAutoRepeat { get; set; }

		public IChangeBufferValue<bool> CloseInfoDialogOnCameraMove { get; set; }

		public IChangeBufferValue<HelicopterInputSetting> HelicopterInput { get; set; }

		public IChangeBufferValue<string> SoundOutputDevice { get; set; }

		public IChangeBufferValue<float> MasterVolume { get; set; }

		public IChangeBufferValue<float> GameMusicVolume { get; set; }

		public IChangeBufferValue<float> RadioVolume { get; set; }

		public IChangeBufferValue<float> VoicesVolume { get; set; }

		public IChangeBufferValue<float> EffectsVolume { get; set; }

		public IChangeBufferValue<bool> KeepAudioPlayingOnFocusLoss { get; set; }

		public IChangeBufferValue<bool> SoundIndications { get; set; }

		public IChangeBufferValue<float> RenderScale { get; set; }

		public IChangeBufferValue<ShadowQualityPresetDescription> ShadowsQualityPreset { get; set; }

		public IChangeBufferValue<bool> AdditionalLights { get; set; }

		public IChangeBufferValue<bool> AdditionalShadows { get; set; }

		public IChangeBufferValue<bool> Postprocessing { get; set; }

		public IChangeBufferValue<bool> VSync { get; set; }

		public IChangeBufferValue<FrameRateSetting> FrameRate { get; set; }

		public IChangeBufferValue<bool> DepthOfField { get; set; }

		public IChangeBufferValue<float> LODBias { get; set; }

		public IChangeBufferValue<bool> LODCrossFade { get; set; }

		public IChangeBufferValue<bool> HDR { get; set; }

		public IChangeBufferValue<bool> HBAO { get; set; }

		public IChangeBufferValue<GrassQualityPresetDescription> GrassQualityPreset { get; set; }

		public IChangeBufferValue<GrassVisibleDistanceDescription> GrassVisibleDistanceFactorPreset { get; set; }

		public IChangeBufferValue<WaterQualityPresetDescription> WaterQualityPreset { get; set; }

		public IChangeBufferValue<bool> ScreenSpaceReflections { get; set; }

		public IChangeBufferValue<bool> AutoExposure { get; set; }

		public IChangeBufferValue<bool> MotionBlur { get; set; }

		public IChangeBufferValue<bool> UIBlur { get; set; }

		public IChangeBufferValue<bool> FullScreen { get; set; }

		public IChangeBufferValue<string> Resolution { get; set; }

		public IChangeBufferValue<SettingsQualityDescription> GraphicsQuality { get; set; }

		public IChangeBufferValue<AnisotropicFiltering> AnisotropicFiltering { get; set; }

		public IChangeBufferValue<int> StreamingMipmapsMemoryBudget { get; set; }

		public IChangeBufferValue<GlobalTextureMipmapLimitSetting> GlobalTextureMipmapLimit { get; set; }

		public IChangeBufferValue<RenderersCullingPresetDescription> RenderersCullingPreset { get; set; }

		public IChangeBufferValue<AntialiasingDescription> AntiAliasingMode { get; set; }

		public IChangeBufferValue<SystemChatSetting> SystemChatOption { get; set; }

		public IChangeBufferValue<bool> SystemChatShowServerMessages { get; set; }

		public IChangeBufferValue<bool> SystemChatShowPartyMessages { get; set; }

		public IChangeBufferValue<bool> SystemChatShowClanMessages { get; set; }

		public IChangeBufferValue<bool> SystemChatShowBattleMessages { get; set; }

		public IChangeBufferValue<bool> MarkChatsAsUnreadWhenANewMessageArrived { get; set; }

		public IChangeBufferValue<bool> PlaySoundWhenANewMessageArrived { get; set; }

		public IChangeBufferValue<bool> EnableBadWordsValidationFilter { get; set; }

		public IChangeBufferValue<bool> ShowMiniChat { get; set; }

		public IChangeBufferValue<VoiceChatMode> VoiceChatMode { get; set; }

		public IChangeBufferValue<float> VoiceChatOutputVolume { get; set; }

		public IChangeBufferValue<float> VoiceChatInputVolume { get; set; }

		public IChangeBufferValue<bool> VoiceChatEchoCancellation { get; set; }

		public IChangeBufferValue<bool> VoiceChatNoiseSuppression { get; set; }

		public IChangeBufferValue<bool> VoiceChatAutoGain { get; set; }

		public IChangeBufferValue<string> VoiceChatInputDevice { get; set; }

		public IChangeBufferValue<bool> AutoApplyEnterToLocationInvite { get; set; }

		public IChangeBufferValue<bool> AutoApplyBecomeRobberInvite { get; set; }

		public IChangeBufferValue<bool> AutoApplyPoliceReinforcementInvite { get; set; }

		public IChangeBufferValue<SocialModel.PermittedSocialGroups> PrivateChatAvailable { get; set; }

		public IChangeBufferValue<SocialModel.PermittedSocialGroups> FriendRequests { get; set; }

		public IChangeBufferValue<SocialModel.PermittedSocialGroups> InvitationsToTheGroup { get; set; }

		public IChangeBufferValue<SocialModel.PermittedSocialGroups> InvitationsToTheClan { get; set; }

		public IChangeBufferValue<bool> StreamerMode { get; set; }

		public IChangeBufferValue<StreamerCaptureBlockMode> StreamerSoftware { get; set; }

		public IChangeBufferValue<string> StreamerSoftwareIp { get; set; }

		public IChangeBufferValue<string> StreamerSoftwarePort { get; set; }

		public IChangeBufferValue<string> StreamerSoftwareSecret { get; set; }

		public IChangeBufferValue<string> StreamerSoftwareSourceName { get; set; }

		public IChangeBufferValue<PerformanceInfoSettings> PerformanceInfoSettings { get; set; }

		public IChangeBufferValue<bool> PerformanceInfoFps { get; set; }

		public IChangeBufferValue<bool> PerformanceInfoPing { get; set; }

		public IChangeBufferValue<bool> PerformanceInfoPacketLoss { get; set; }

		public IChangeBufferValue<bool> PerformanceNetStats { get; set; }

		public IChangeBufferValue<bool> PerformanceNetGraph { get; set; }

		public IChangeBufferValue<bool> InfoHints { get; set; }

		public IChangeBufferValue<bool> PresentationDialog { get; set; }

		public IChangeBufferValue<string> Controls { get; set; }

		public IChangeBufferValue<bool> VehicleAimPointEnabled { get; set; }

		public IChangeBufferValue<bool> AimPointKickEnabled { get; set; }

		public IChangeBufferValue<bool> IsAimAssistEnabled { get; set; }

		public IChangeBufferValue<bool> IsAutoFireEnabled { get; set; }

		public IChangeBufferValue<bool> IsAutoAimEnabled { get; set; }

		public IChangeBufferValue<bool> IsBattleAssistanceLawless { get; set; }
	}
}
