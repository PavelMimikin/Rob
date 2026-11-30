using Content.Disposable;
using Game.Common;
using Game.Global.Clan.ClanSettings;
using Game.Global.Codex.Views;
using Game.Global.ModalDialog.Description;
using Game.Global.ModalDialog.DoubleInfoPanel;
using Game.Global.ModalDialog.IconInfoPanel;
using Game.Global.ModalDialog.LayoutItems;
using Game.Global.ModalDialog.TransferCoin;
using Game.Global.RegionSwitch;
using Inputs;
using UI;
using UnityEngine;

namespace Game.Global.ModalDialog
{
	public class ModalDialogComponentFactory
	{
		private readonly DeviceModel _deviceModel;

		private readonly GlobalScreenContent _globalScreenContent;

		public ModalDialogComponentFactory(DeviceModel deviceModel, GlobalScreenContent globalScreenContent)
		{
		}

		public IDisposableContent<ModalDialogView> GenerateModalDialog(Transform canvasParent)
		{
			return null;
		}

		public IDisposableContent<ModalDescriptionView> GenerateDescriptionView(RectTransform contentContainer)
		{
			return null;
		}

		public IDisposableContent<SliderInputFieldView> GenerateSliderInputFieldView(RectTransform contentContainer)
		{
			return null;
		}

		public IDisposableContent<SliderView> GenerateSliderView(RectTransform contentContainer)
		{
			return null;
		}

		public IDisposableContent<MinMaxSliderView> GenerateMinMaxSliderView(RectTransform parent)
		{
			return null;
		}

		public IDisposableContent<ModalTransferCoinView> GenerateTransferCoinView(RectTransform contentContainer)
		{
			return null;
		}

		public IDisposableContent<InputFieldWithErrorView> GenerateSearchView(RectTransform contentContainer)
		{
			return null;
		}

		public IDisposableContent<TimeSliderView> GenerateSliderTimeView(RectTransform contentContainer)
		{
			return null;
		}

		public IDisposableContent<ModalIconInfoPanelView> GenerateIconInfoPanelView(RectTransform contentContainer)
		{
			return null;
		}

		public IDisposableContent<ModalDoubleInfoPanelView> GenerateDoubleInfoPanelView(RectTransform contentContainer)
		{
			return null;
		}

		public IDisposableContent<CodexPageView> GenerateModalHintsView(RectTransform contentContainer)
		{
			return null;
		}

		public IDisposableContent<ModalDescriptionView> GenerateCatchyHintView(RectTransform contentContainer)
		{
			return null;
		}

		public IDisposableContent<RadioGroupView> GenerateRadioGroupView(RectTransform contentContainer)
		{
			return null;
		}

		public IDisposableContent<RegionEntryView> GenerateRegionEntryView(RectTransform contentContainer)
		{
			return null;
		}

		public IDisposableContent<RegionSwitchListView> GenerateRegionSwitchListView(RectTransform contentContainer)
		{
			return null;
		}

		public IDisposableContent<LayoutItemsModalDialogView> GenerateLayoutItemsView(RectTransform contentContainer)
		{
			return null;
		}

		public IDisposableContent<ItemLayoutDialogView> GenerateLayoutItemView(RectTransform itemsContainer)
		{
			return null;
		}
	}
}
