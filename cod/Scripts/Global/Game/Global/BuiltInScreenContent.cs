using AK.Wwise;
using ColorTheme;
using Content;
using Content.ContentWrappers;
using Game.Battle;
using Game.Battle.ServerShutdownNotifications;
using Game.Common;
using Game.Global.Ban;
using Game.Global.Hardware;
using Game.Global.Localization;
using Game.Global.ServerShutdownNotifications;
using Game.Global.Settings;
using Inputs;
using UnityEngine;

namespace Game.Global
{
	public class BuiltInScreenContent : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private GameObject _serverShutdownNotification;

		[SerializeField]
		private GameObject _authorizationDialog;

		[SerializeField]
		private Bank _builtInBank;

		[field: SerializeField]
		public GameObject WwiseInitialize { get; set; }

		[field: Space]
		[field: SerializeField]
		public ResolutionViewDescription ResolutionViewDescription { get; private set; }

		[field: SerializeField]
		public GameLoadingStepsViewDescription GameLoadingStepsViewDescription { get; private set; }

		[field: SerializeField]
		public LoadingScreenBackgroundsViewDescription LoadingScreenBackgroundsViewDescription { get; private set; }

		[field: SerializeField]
		public BuiltInLocalization Localization { get; private set; }

		[field: SerializeField]
		public SoundLocalizationViewDescription SoundLocalizationViewDescription { get; private set; }

		[field: SerializeField]
		public ServerShutdownNotificationsViewDescription ServerShutdownNotificationsViewDescription { get; private set; }

		[field: SerializeField]
		public LoadingScreenTipDescriptions LoadingScreenTipDescriptions { get; private set; }

		[field: SerializeField]
		public ColorThemeViewDescription ColorThemeViewDescription { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent InBuildSpriteAtlas { get; private set; }

		[field: SerializeField]
		public BanReasonViewDescriptions BanReasonViewDescriptions { get; private set; }

		[field: SerializeField]
		public RegionClusterViewDescriptions RegionClusterViewDescriptions { get; private set; }

		[field: SerializeField]
		public SettingsPreset StandaloneSettingsCollection { get; private set; }

		[field: SerializeField]
		public SettingsPreset MobileSettingsCollection { get; private set; }

		[field: SerializeField]
		public AdvancedGameSettings StandaloneAdvancedGameSettings { get; private set; }

		[field: SerializeField]
		public AdvancedGameSettings MobileAdvancedGameSettings { get; private set; }

		[field: SerializeField]
		public HardwareRequirementsDescription HardwareRequirements { get; private set; }

		public CachedBuiltInContent<ServerShutdownNotificationView> ServerShutdownNotificationView { get; private set; }

		public SoundBankContent BuiltInSoundBank { get; private set; }

		public SettingsPreset GetSettingsPreset(DeviceId deviceId)
		{
			return null;
		}

		public AdvancedGameSettings GetAdvancedGameSettings(DeviceId deviceId)
		{
			return null;
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
