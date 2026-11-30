using System;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace Game.Global.TooltipHintButton
{
	[Serializable]
	public class TooltipHintButtonView
	{
		[SerializeField]
		[Tooltip("Текст с названием действия (разделить, выбросить, использовать...)")]
		private LocalizeStringEvent _title;

		[SerializeField]
		private GameObject _holdArrow;

		[SerializeField]
		[Tooltip("Иконки действий (компьютерная мышь с подсвеченными кнопками)")]
		private GameObjectComponent<Image> _hintIcon;

		[SerializeField]
		[Tooltip("Текст дейтсвий (ALT, SHIFT, CTRL...)")]
		private GameObjectComponent<TextMeshProUGUI> _hintText;

		[SerializeField]
		private GameObject _hintContainer;

		[SerializeField]
		private GameObject _hintSplitContainer;

		[field: SerializeField]
		public ClickButtonView BackHint { get; private set; }

		public void ActivateBackHint()
		{
		}

		public void ActivateTextHint(LocalizedString title, InputAction inputAction)
		{
		}

		public void Deactivate()
		{
		}

		private string GetHintText(InputAction inputAction)
		{
			return null;
		}
	}
}
