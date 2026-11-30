using System;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	[Serializable]
	public class SettingsKeys
	{
		[field: SerializeField]
		public LocalizedString[] FrameRate { get; private set; }

		[field: SerializeField]
		public LocalizedString[] GrassDistances { get; private set; }

		[field: SerializeField]
		public LocalizedString[] HelicopterInput { get; private set; }

		[field: SerializeField]
		public LocalizedString AntiAliasingDisabled { get; private set; }

		[field: SerializeField]
		public LocalizedString[] ShadowQualityPresets { get; private set; }

		[field: SerializeField]
		public LocalizedString[] RenderersCullingPresets { get; private set; }

		[field: SerializeField]
		public LocalizedString[] GrassQualityPresets { get; private set; }

		[field: SerializeField]
		public LocalizedString[] GrassQualityPresetsWithoutDisabled { get; private set; }

		[field: SerializeField]
		public LocalizedString[] WaterQualityPresets { get; private set; }

		[field: SerializeField]
		public LocalizedString[] GlobalTextureMipmapLimit { get; private set; }

		[field: SerializeField]
		public LocalizedString ToDefaultHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString ToDefaultDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString CloseHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString CloseDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString EmptyBinderKey { get; private set; }

		[field: SerializeField]
		public LocalizedString[] SettingQuality { get; private set; }

		[field: SerializeField]
		public LocalizedString[] SoundLocalization { get; private set; }

		[field: SerializeField]
		public LocalizedString[] SystemChatOptions { get; private set; }

		[field: SerializeField]
		public LocalizedString[] PerformanceInfoOptions { get; private set; }

		[field: SerializeField]
		public LocalizedString[] PermittedSocialGroupsOptions { get; private set; }

		[field: SerializeField]
		public LocalizedString[] StreamerSoftwares { get; private set; }

		[field: SerializeField]
		public LocalizedString[] VoiceChatModes { get; private set; }

		[field: SerializeField]
		public LocalizedString SoundDefaultDevice { get; private set; }

		[field: SerializeField]
		public LocalizedString SceneReloadRequiredHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString SceneReloadRequiredDescription { get; private set; }

		[field: Header("Notifications")]
		[field: SerializeField]
		public LocalizedString CopyToClipboard { get; private set; }
	}
}
