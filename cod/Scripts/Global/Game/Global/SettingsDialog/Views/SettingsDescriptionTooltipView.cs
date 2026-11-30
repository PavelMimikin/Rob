using System;
using ColorTheme;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Global.SettingsDialog.Views
{
	[Serializable]
	public class SettingsDescriptionTooltipView
	{
		private GameObject _currentTooltip;

		private bool? _interactable;

		[field: SerializeField]
		public GameObject SettingDescriptionPanel { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent SettingDescriptionTitle { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent SettingDescriptionText { get; private set; }

		[field: SerializeField]
		private GraphicsPalette SettingDescriptionTitleGraphicsPalette { get; set; }

		[field: SerializeField]
		private GraphicsPalette SettingDescriptionTextGraphicsPalette { get; set; }

		[field: Space]
		[field: SerializeField]
		public GameObject ErrorDescriptionPanel { get; private set; }

		[field: Space]
		[field: SerializeField]
		private PaletteColor ActiveTextColor { get; set; }

		[field: SerializeField]
		private PaletteColor InactiveTextColor { get; set; }

		public static SettingsElementView GetElementByPosition(SettingsElementView[] elementsView, Vector2 tapPosition)
		{
			return null;
		}

		public void ShowTooltip(SettingsElementView elementView)
		{
		}

		private void SetDescriptionInteractableColor(bool interactable)
		{
		}

		private void SetErrorDescriptionActiveState(bool errorActiveSelf)
		{
		}
	}
}
