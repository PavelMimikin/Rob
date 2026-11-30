using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core;
using Core.Updater;
using Framework.Core.Identified;
using Game.Global.ModalDialog.Countdown;
using Game.Global.ModalDialog.DoubleInfoPanel;
using Game.Global.ModalDialog.Hints;
using Game.Global.ModalDialog.IconInfoPanel;
using Game.Global.ModalDialog.LayoutItems;
using Game.Global.ModalDialog.ToggleGroup;
using Game.Global.ModalDialog.TransferCoin;
using Game.Global.ModalDialog.Views;
using Game.Global.RegionSwitch;
using JetBrains.Annotations;
using UI;
using UnityEngine.InputSystem;
using UnityEngine.Localization;

namespace Game.Global.ModalDialog
{
	public class ModalDialogBuilder
	{
		[CompilerGenerated]
		private readonly ModalDialogData _003CModalDialogDataModel_003Ek__BackingField;

		private readonly ModalDialogModel _modalDialogModel;

		public ModalDialogData ModalDialogDataModel
		{
			[CompilerGenerated]
			get
			{
				return _003CModalDialogDataModel_003Ek__BackingField;
			}
		}

		public ModalDialogBuilder(ModalDialogModel modalDialogModel)
		{
		}

		public ModalDialogBuilder OpenDialog()
		{
			return null;
		}

		public ModalDialogBuilder SetOnClosedDialogAction(Action onCloseDialog)
		{
			return null;
		}

		public ModalDialogBuilder SetOnCloseClick([NotNull] Action closeDialogAction)
		{
			return null;
		}

		public ModalDialogBuilder DisableCloseDialogButton()
		{
			return null;
		}

		public ModalDialogBuilder SetPlayCloseSound(bool isPlayCloseSound, bool isPlayCloseSoundOnPrimary, bool isPlayCloseSoundOnSecondary)
		{
			return null;
		}

		public ModalDialogBuilder SetDialogValidator(Func<bool> dialogValidator)
		{
			return null;
		}

		public ModalDialogBuilder AddUpdater(IUpdater updater)
		{
			return null;
		}

		public ModalDialogBuilder AddUpdaters(List<IUpdater> updaters)
		{
			return null;
		}

		public ModalDialogBuilder SetTitle(LocalizedString title)
		{
			return null;
		}

		public ModalDialogBuilder SetPrimaryButton(LocalizedString text, Action onButtonClick, InputAction inputAction, Func<bool> validateButtonClick = null, ConfirmationMode confirmationMode = ConfirmationMode.Instant)
		{
			return null;
		}

		public ModalDialogBuilder SetPrimaryButton(LocalizedString text, Action onButtonClick, InputAction inputAction, ModalDialogView.PrimaryButtonMode primaryButtonMode, Func<bool> validateButtonClick = null, ConfirmationMode confirmationMode = ConfirmationMode.Instant)
		{
			return null;
		}

		public ModalDialogBuilder SetSecondaryButton(LocalizedString text, Action onButtonClick, InputAction inputAction, Func<bool> validateButtonClick = null)
		{
			return null;
		}

		public ModalDialogBuilder SetCancelButton(LocalizedString text, Action cancelAction, InputAction inputAction)
		{
			return null;
		}

		public ModalDialogBuilder SetCheckbox(bool isActive)
		{
			return null;
		}

		public ModalDialogBuilder SetCountdown(long timeLeft, ModalCountdownState state)
		{
			return null;
		}

		public ModalDialogBuilder AddDescription(IText text, ModalAlignment modalAlignment)
		{
			return null;
		}

		public ModalDialogBuilder AddModalViewDescription<T>(T viewDescription) where T : IIdentified
		{
			return null;
		}

		public ModalDialogBuilder AddSlider(SliderModel component)
		{
			return null;
		}

		public ModalDialogBuilder AddTransferCoin(ModalTransferCoinModel component)
		{
			return null;
		}

		public ModalDialogBuilder AddInputField(ModalInputFieldModel component)
		{
			return null;
		}

		public ModalDialogBuilder AddIconInfoPanel(ModalIconInfoPanelModel component)
		{
			return null;
		}

		public ModalDialogBuilder AddDoubleInfoPanel(ModalDoubleInfoPanelModel component)
		{
			return null;
		}

		public ModalDialogBuilder AddCatchyHint(ModalCatchyHintModel component)
		{
			return null;
		}

		public ModalDialogBuilder AddRadioGroup(ModalRadioGroupModel component)
		{
			return null;
		}

		public ModalDialogBuilder AddRegionSwitchList(RegionSwitchListModel component)
		{
			return null;
		}

		public ModalDialogBuilder AddLayoutItems(ModalLayoutItemsModel component)
		{
			return null;
		}

		public ModalDialogBuilder InvokeCloseClickOnDisposable(IRegisterDisposable parentRegisterDisposable)
		{
			return null;
		}
	}
}
