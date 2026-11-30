using AK.Wwise;
using Content;
using Content.ContentWrappers;
using Game.Global;
using Game.Global.Achievement;
using Game.Global.BattlePass;
using Game.Global.Chat;
using Game.Global.Clan;
using Game.Global.Clan.ClanSettings;
using Game.Global.Clan.ViewDescriptions;
using Game.Global.Codex;
using Game.Global.FeatureToggles;
using Game.Global.Inventory;
using Game.Global.Localization;
using Game.Global.Mail;
using Game.Global.Offers;
using Game.Global.Prison;
using Game.Global.ReportUser;
using Game.Global.Reputation;
using Game.Global.Sectors;
using Game.Global.Settings;
using Game.Global.SkinCenter.Scene;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Game.Global.SoundEmit;
using Game.Global.Sounds;
using Game.Global.SpaceState;
using Game.Global.Tattoo;
using Game.Global.Tutorial;
using Game.Global.UI;
using Game.Global.UserColor;
using Game.Global.VoiceChat;
using Game.Realm.Sectors;
using UI.NumberSuffix;
using UI.Ping;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Rendering.Universal;

namespace Game.Common
{
	public class GlobalScreenContent : ScriptableObject, ISerializationCallbackReceiver
	{
		public KeyboardMouseGlobalScreenContent KeyboardMouse;

		public TouchGlobalScreenContent Touch;

		[SerializeField]
		private AssetReference _skinCenterScene;

		[SerializeField]
		private AssetReference _reputationScene;

		[SerializeField]
		private AssetReferenceT<UniversalRenderPipelineAsset> _standaloneUrpSettings;

		[SerializeField]
		private AssetReferenceT<UniversalRenderPipelineAsset> _mobileUrpSettings;

		[SerializeField]
		private AssetReference _settingsDialogView;

		[SerializeField]
		private AssetReference _soundEmitterView;

		[SerializeField]
		private AssetReference _clanCellEmblemView;

		[SerializeField]
		private Bank _global;

		[field: SerializeField]
		public RTPC MasterSound { get; private set; }

		[field: SerializeField]
		public RTPC GameMusicRtpc { get; private set; }

		[field: SerializeField]
		public RTPC RadioRtpc { get; private set; }

		[field: SerializeField]
		public RTPC VoicesRtpc { get; private set; }

		[field: SerializeField]
		public RTPC EffectsRtpc { get; private set; }

		[field: SerializeField]
		public RTPC BattleVoiceChatVolume { get; private set; }

		[field: SerializeField]
		public GlobalLocalizationKeys LocalizationKeys { get; private set; }

		[field: SerializeField]
		public PrisonViewDescription PrisonViewDescription { get; private set; }

		[field: SerializeField]
		public TattooUnlockInfoViewDescriptions TattooUnlockInfoViewDescriptions { get; private set; }

		[field: SerializeField]
		public TattooViewDescriptions TattooDescriptions { get; private set; }

		[field: SerializeField]
		public GlobalNotificationDescription GlobalNotificationDescription { get; private set; }

		[field: SerializeField]
		public GlobalUISoundsViewDescription SoundsDescription { get; private set; }

		[field: SerializeField]
		public UISoundEnumViewDescriptions UISoundEnumViewDescriptions { get; private set; }

		[field: SerializeField]
		public InventoryItemViewDescriptions InventoryItemViewDescriptions { get; private set; }

		[field: SerializeField]
		public InventoryItemTypeViewDescriptions InventoryItemTypeViewDescriptions { get; private set; }

		[field: SerializeField]
		public SectorsViewDescription SectorsViewDescription { get; private set; }

		[field: SerializeField]
		public LocationNameViewDescriptions LocationNameViewDescriptions { get; private set; }

		[field: SerializeField]
		public ClanEnterTypeViewDescriptions ClanEnterTypeViewDescriptions { get; private set; }

		[field: SerializeField]
		public ClanEmblemViewDescriptions ClanEmblemViewDescriptions { get; private set; }

		[field: SerializeField]
		public ClanLanguageViewDescriptions ClanLanguageViewDescriptions { get; private set; }

		[field: SerializeField]
		public ClanRankViewDescriptions ClanRankViewDescriptions { get; private set; }

		[field: SerializeField]
		public ClanLogTypeViewDescriptions ClanLogTypeViewDescriptions { get; private set; }

		[field: SerializeField]
		public MailViewDescriptions MailViewDescriptions { get; private set; }

		[field: SerializeField]
		public BattlePassViewDescriptions BattlePassViewDescriptions { get; private set; }

		[field: SerializeField]
		public BattlePassRandomItemViewDescriptions BattlePassRandomItemViewDescriptions { get; private set; }

		[field: SerializeField]
		public UnknownNickNameRuleViewDescription UnknownNickNameRuleViewDescription { get; private set; }

		[field: SerializeField]
		public ClanConquestObjectTypeViewDescriptions ClanConquestObjectTypeViewDescriptions { get; private set; }

		[field: SerializeField]
		public ClanBattleCompetitorsTeamsSizeViewDescriptions ClanBattleCompetitorsTeamsSizeViewDescriptions { get; private set; }

		[field: SerializeField]
		public TierViewDescriptions TierViewDescriptions { get; private set; }

		[field: SerializeField]
		public CarSkinViewDescriptions CarSkinViewDescriptions { get; private set; }

		[field: SerializeField]
		public HelicopterSkinViewDescriptions HelicopterSkinViewDescriptions { get; private set; }

		[field: SerializeField]
		public CharacterTabViewDescriptions CharacterTabViewDescriptions { get; private set; }

		[field: SerializeField]
		public CharacterColorTabViewDescriptions CharacterColorTabViewDescriptions { get; private set; }

		[field: SerializeField]
		public CustomizerViewDescription CustomizerViewDescription { get; private set; }

		[field: SerializeField]
		public CodexViewDescriptions CodexViewDescriptions { get; private set; }

		[field: SerializeField]
		public CodexBuffsViewDescriptions CodexBuffsViewDescriptions { get; private set; }

		[field: SerializeField]
		public EmotionViewDescriptions EmotionViewDescriptions { get; private set; }

		[field: SerializeField]
		public EmotionSlotViewDescriptions EmotionSlotViewDescriptions { get; private set; }

		[field: SerializeField]
		public WeaponBaseViewDescriptions WeaponBaseViewDescriptions { get; private set; }

		[field: SerializeField]
		public WeaponSkinViewDescriptions WeaponSkinViewDescriptions { get; private set; }

		[field: SerializeField]
		public SkinCenterCellSizesViewDescription KeyboardSkinCenterCellSizesViewDescription { get; private set; }

		[field: SerializeField]
		public SkinCenterCellSizesViewDescription TouchSkinCenterCellSizesViewDescription { get; private set; }

		[field: SerializeField]
		public CryptoCoinsPackViewDescriptions CryptoCoinsPackViewDescriptions { get; private set; }

		[field: SerializeField]
		public SpaceStatesViewDescription SpaceStatesViewDescription { get; private set; }

		[field: SerializeField]
		public ClanLogsViewDescription KeyboardMouseClanLogsViewDescription { get; private set; }

		[field: SerializeField]
		public ClanLogsViewDescription TouchClanLogsViewDescription { get; private set; }

		[field: SerializeField]
		public ConfiscationDescription ConfiscationDescription { get; private set; }

		[field: SerializeField]
		public ChatViewDescription ChatViewDescription { get; private set; }

		[field: SerializeField]
		public SwitchRealmViewDescription SwitchRealmViewDescription { get; private set; }

		[field: SerializeField]
		public PingViewDescriptions PingViewDescriptions { get; private set; }

		[field: SerializeField]
		public TutorialStepViewDescriptions TutorialViewDescriptions { get; private set; }

		[field: SerializeField]
		public UserColorViewDescriptions UserColorViewDescriptions { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent FullSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent FullSpriteAtlas4kGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent EmotionsSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public BuffViewDescriptions BuffViewDescriptions { get; private set; }

		[field: SerializeField]
		public VoiceChatViewDescription VoiceChatViewDescription { get; private set; }

		[field: SerializeField]
		public ReportReasonViewDescriptions ReportReasonViewDescriptions { get; private set; }

		[field: SerializeField]
		public InputValidatorAssets InputValidators { get; private set; }

		[field: SerializeField]
		public NumberSuffixViewDescriptions NumberSuffixViewDescriptions { get; private set; }

		[field: SerializeField]
		public SkinCenterShopPacksViewDescriptions SkinCenterShopPacksViewDescriptions { get; private set; }

		[field: SerializeField]
		public SkinCenterCryptoCoinsViewDescriptions SkinCenterCryptoCoinsViewDescriptions { get; private set; }

		[field: SerializeField]
		public AchievementViewDescriptions AchievementViewDescriptions { get; private set; }

		[field: SerializeField]
		public ShaderWarmupViewDescriptions ShaderWarmupViewDescriptions { get; private set; }

		[field: SerializeField]
		public FeatureTogglesScriptableObject FeatureTogglesScriptableObject { get; private set; }

		[field: SerializeField]
		public CommunityReferenceDescription CommunityReferenceDescription { get; private set; }

		public SceneContent<SkinCenterSceneView> SkinCenterScene { get; private set; }

		public SceneContent<ReputationSceneView> ReputationScene { get; private set; }

		public INotInstantiateContent<UniversalRenderPipelineAsset> StandaloneUrpSettings { get; private set; }

		public INotInstantiateContent<UniversalRenderPipelineAsset> MobileUrpSettings { get; private set; }

		public LoadedComponentContent<TouchSettingsDialogView> TouchSettingsDialogView { get; private set; }

		public PooledLoadedComponentContent<SoundEmitterView> SoundEmitterView { get; private set; }

		public PooledLoadedComponentContent<ClanCellEmblemView> ClanCellEmblemView { get; private set; }

		public SoundBankContent Global { get; private set; }

		public SoundEmitter SoundEmitter { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
