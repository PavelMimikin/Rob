using System;
using Content.ContentWrappers;
using Game.Global.ModalDialog.Button;
using Game.Global.ModalDialog.Countdown;
using Game.Global.UI;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.ModalDialog
{
	public class ModalDialogView : MonoBehaviour, IComponentContent
	{
		public enum PrimaryButtonMode
		{
			Primary = 0,
			RedWithTrashCan = 1
		}

		[field: SerializeField]
		public CompositeButtonView Close { get; private set; }

		[field: SerializeField]
		private ButtonView ButtonPrimary { get; set; }

		[field: SerializeField]
		private ButtonView ButtonPrimaryRed { get; set; }

		[field: SerializeField]
		public EnumStateElement<PrimaryButtonMode> PrimaryButtonState { get; private set; }

		[field: SerializeField]
		public Animator ButtonAnimatorPrimary { get; private set; }

		[field: SerializeField]
		public GameObject ButtonPrimaryHintHolder { get; private set; }

		[field: SerializeField]
		public InputTextView ButtonPrimaryHint { get; private set; }

		[field: SerializeField]
		public TextLabel<TimeSpan> ButtonPrimaryCooldownText { get; private set; }

		[field: SerializeField]
		public ButtonView ButtonSecondary { get; private set; }

		[field: SerializeField]
		public GameObject ButtonSecondaryHintHolder { get; private set; }

		[field: SerializeField]
		public InputTextView ButtonSecondaryHint { get; private set; }

		[field: SerializeField]
		public ToggleStateView ToggleView { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent Title { get; private set; }

		[field: SerializeField]
		public ModalCountdownView ModalCountdownView { get; private set; }

		[field: SerializeField]
		public ClickButtonView Background { get; private set; }

		[field: SerializeField]
		public RectTransform ContentContainer { get; private set; }

		[field: SerializeField]
		public RuntimeAnimatorController ButtonAnimatorWithSimpleControllerPrimary { get; private set; }

		[field: SerializeField]
		public RuntimeAnimatorController ButtonAnimatorWithHotkeyControllerPrimary { get; private set; }

		public ButtonView GetPrimaryButton()
		{
			return null;
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
