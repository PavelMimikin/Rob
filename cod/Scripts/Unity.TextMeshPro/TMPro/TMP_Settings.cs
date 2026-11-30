using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.TextCore;

namespace TMPro
{
	[Serializable]
	[ExcludeFromPreset]
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/TextMeshPro/Settings.html")]
	public class TMP_Settings : ScriptableObject
	{
		public class LineBreakingTable
		{
			public HashSet<uint> leadingCharacters;

			public HashSet<uint> followingCharacters;
		}

		private static TMP_Settings s_Instance;

		[SerializeField]
		internal string assetVersion;

		internal static string s_CurrentAssetVersion;

		[FormerlySerializedAs("m_enableWordWrapping")]
		[SerializeField]
		private TextWrappingModes m_TextWrappingMode;

		[SerializeField]
		private bool m_enableKerning;

		[SerializeField]
		private List<OTL_FeatureTag> m_ActiveFontFeatures;

		[SerializeField]
		private bool m_enableExtraPadding;

		[SerializeField]
		private bool m_enableTintAllSprites;

		[SerializeField]
		private bool m_enableParseEscapeCharacters;

		[SerializeField]
		private bool m_EnableRaycastTarget;

		[SerializeField]
		private bool m_GetFontFeaturesAtRuntime;

		[SerializeField]
		private int m_missingGlyphCharacter;

		[SerializeField]
		private bool m_ClearDynamicDataOnBuild;

		[SerializeField]
		private bool m_warningsDisabled;

		[SerializeField]
		private TMP_FontAsset m_defaultFontAsset;

		[SerializeField]
		private string m_defaultFontAssetPath;

		[SerializeField]
		private float m_defaultFontSize;

		[SerializeField]
		private float m_defaultAutoSizeMinRatio;

		[SerializeField]
		private float m_defaultAutoSizeMaxRatio;

		[SerializeField]
		private Vector2 m_defaultTextMeshProTextContainerSize;

		[SerializeField]
		private Vector2 m_defaultTextMeshProUITextContainerSize;

		[SerializeField]
		private bool m_autoSizeTextContainer;

		[SerializeField]
		private bool m_IsTextObjectScaleStatic;

		[SerializeField]
		private List<TMP_FontAsset> m_fallbackFontAssets;

		[SerializeField]
		private bool m_matchMaterialPreset;

		[SerializeField]
		private bool m_HideSubTextObjects;

		[SerializeField]
		private TMP_SpriteAsset m_defaultSpriteAsset;

		[SerializeField]
		private string m_defaultSpriteAssetPath;

		[SerializeField]
		private bool m_enableEmojiSupport;

		[SerializeField]
		private uint m_MissingCharacterSpriteUnicode;

		[SerializeField]
		private List<TMP_Asset> m_EmojiFallbackTextAssets;

		[SerializeField]
		private string m_defaultColorGradientPresetsPath;

		[SerializeField]
		private TMP_StyleSheet m_defaultStyleSheet;

		[SerializeField]
		private string m_StyleSheetsResourcePath;

		[SerializeField]
		private TextAsset m_leadingCharacters;

		[SerializeField]
		private TextAsset m_followingCharacters;

		[SerializeField]
		private LineBreakingTable m_linebreakingRules;

		[SerializeField]
		private bool m_UseModernHangulLineBreakingRules;

		public static string version
		{
			get
			{
				return null;
			}
		}

		public static TextWrappingModes textWrappingMode
		{
			get
			{
				return TextWrappingModes.NoWrap;
			}
		}

		[Obsolete("The \"enableKerning\" property has been deprecated. Use the \"fontFeatures\" property to control what features are enabled by default on newly created text components.")]
		public static bool enableKerning
		{
			get
			{
				return false;
			}
		}

		public static List<OTL_FeatureTag> fontFeatures
		{
			get
			{
				return null;
			}
		}

		public static bool enableExtraPadding
		{
			get
			{
				return false;
			}
		}

		public static bool enableTintAllSprites
		{
			get
			{
				return false;
			}
		}

		public static bool enableParseEscapeCharacters
		{
			get
			{
				return false;
			}
		}

		public static bool enableRaycastTarget
		{
			get
			{
				return false;
			}
		}

		public static bool getFontFeaturesAtRuntime
		{
			get
			{
				return false;
			}
		}

		public static int missingGlyphCharacter
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static bool clearDynamicDataOnBuild
		{
			get
			{
				return false;
			}
		}

		public static bool warningsDisabled
		{
			get
			{
				return false;
			}
		}

		public static TMP_FontAsset defaultFontAsset
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string defaultFontAssetPath
		{
			get
			{
				return null;
			}
		}

		public static float defaultFontSize
		{
			get
			{
				return 0f;
			}
		}

		public static float defaultTextAutoSizingMinRatio
		{
			get
			{
				return 0f;
			}
		}

		public static float defaultTextAutoSizingMaxRatio
		{
			get
			{
				return 0f;
			}
		}

		public static Vector2 defaultTextMeshProTextContainerSize
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		public static Vector2 defaultTextMeshProUITextContainerSize
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		public static bool autoSizeTextContainer
		{
			get
			{
				return false;
			}
		}

		public static bool isTextObjectScaleStatic
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static List<TMP_FontAsset> fallbackFontAssets
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static bool matchMaterialPreset
		{
			get
			{
				return false;
			}
		}

		public static bool hideSubTextObjects
		{
			get
			{
				return false;
			}
		}

		public static TMP_SpriteAsset defaultSpriteAsset
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string defaultSpriteAssetPath
		{
			get
			{
				return null;
			}
		}

		public static bool enableEmojiSupport
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static uint missingCharacterSpriteUnicode
		{
			get
			{
				return 0u;
			}
			set
			{
			}
		}

		public static List<TMP_Asset> emojiFallbackTextAssets
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string defaultColorGradientPresetsPath
		{
			get
			{
				return null;
			}
		}

		public static TMP_StyleSheet defaultStyleSheet
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string styleSheetsResourcePath
		{
			get
			{
				return null;
			}
		}

		public static TextAsset leadingCharacters
		{
			get
			{
				return null;
			}
		}

		public static TextAsset followingCharacters
		{
			get
			{
				return null;
			}
		}

		public static LineBreakingTable linebreakingRules
		{
			get
			{
				return null;
			}
		}

		public static bool useModernHangulLineBreakingRules
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static TMP_Settings instance
		{
			get
			{
				return null;
			}
		}

		internal static bool isTMPSettingsNull
		{
			get
			{
				return false;
			}
		}

		internal void SetAssetVersion()
		{
		}

		public static TMP_Settings LoadDefaultSettings()
		{
			return null;
		}

		public static TMP_Settings GetSettings()
		{
			return null;
		}

		public static TMP_FontAsset GetFontAsset()
		{
			return null;
		}

		public static TMP_SpriteAsset GetSpriteAsset()
		{
			return null;
		}

		public static TMP_StyleSheet GetStyleSheet()
		{
			return null;
		}

		public static void LoadLinebreakingRules()
		{
		}

		private static HashSet<uint> GetCharacters(TextAsset file)
		{
			return null;
		}
	}
}
