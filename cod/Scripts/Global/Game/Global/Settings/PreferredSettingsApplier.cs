using AK.Wwise;
using Game.Common;
using Game.Global.Chat;
using Game.Rendering;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace Game.Global.Settings
{
	public class PreferredSettingsApplier
	{
		private const string _uiBlurKeyword = "_UI_BLUR_ENABLED";

		private readonly GlobalModel _globalModel;

		private readonly UniversalRenderPipelineAsset _asset;

		private readonly ResolutionViewDescription _resolutionViewDescription;

		private readonly SoundLocalizationViewDescription _soundLocalizationViewDescription;

		private readonly InputActionAsset _actionAsset;

		private readonly ShaderWarmupViewDescriptions _shaderWarmupViewDescriptions;

		private readonly RTPC _masterSound;

		private readonly RTPC _gameMusicVolume;

		private readonly RTPC _radioVolume;

		private readonly RTPC _voicesVolume;

		private readonly RTPC _effectsVolume;

		private readonly RTPC _battleVoiceChatVolume;

		private string _soundOutputDeviceName;

		public PreferredSettingsApplier(GlobalModel globalModel, GlobalScreenContent globalScreenContent, UniversalRenderPipelineAsset asset, ResolutionViewDescription resolutionViewDescription, SoundLocalizationViewDescription soundLocalizationViewDescription, InputActionAsset actionAsset)
		{
		}

		public void ApplyGameSettings(GameSetting gameSetting, AdvancedGameSettings advancedGameSettings)
		{
		}

		private void ApplyAdditionalLights(bool additionalLights)
		{
		}

		private void ApplySdfDependentEffects(bool grassEffectsEnabled, bool waterEffectsEnabled)
		{
		}

		private void ApplyShadowSettings(ShadowsQualityPreset shadowQualityPreset, bool castAdditionalShadows)
		{
		}

		public void ApplySound(GameSetting gameSetting)
		{
		}

		private void ApplySoundOutputDevice(GameSetting gameSetting, IChangeBufferValue<string> deviceSetting)
		{
		}

		private SystemChatPreference GetChatPreference(GameSettingsModel settings)
		{
			return SystemChatPreference.None;
		}
	}
}
