using System;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
using Game.Global.SkinCenter.Context;
using Game.Global.SkinCenter.UI.Views;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterItemView : MonoBehaviour, IComponentContent, IPointerEnterHandler, IEventSystemHandler
	{
		private bool? _selected;

		private bool? _confirmed;

		private int? _lastIndex;

		private bool? _hasName;

		private bool? _hasCoinsCount;

		private bool? _isActive;

		[TupleElementNames(new string[] { "owned", "max" })]
		private ValueTuple<int?, int?> _itemParts;

		private CharacterSexDescription _sexData;

		private int? _wasNewlyUnlockedCount;

		[field: SerializeField]
		private ImageView Image { get; set; }

		[field: SerializeField]
		private ImageExtend NativeImage { get; set; }

		[field: SerializeField]
		private GameObject Confirmed { get; set; }

		[field: SerializeField]
		private EnumStateElement<CellLockedType> LockedState { get; set; }

		[field: SerializeField]
		private EnumStateElement<RarityItem> Rare { get; set; }

		[field: SerializeField]
		private TextMeshProUGUI Index { get; set; }

		[field: SerializeField]
		private LocalizeStringEvent Name { get; set; }

		[field: SerializeField]
		private Button Button { get; set; }

		[field: SerializeField]
		private Animator ButtonAnimation { get; set; }

		[field: SerializeField]
		private GameObject ItemParts { get; set; }

		[field: SerializeField]
		private TextLabel<int, int> ItemPartsText { get; set; }

		[field: SerializeField]
		private TextMeshProUGUI CoinsCountText { get; set; }

		[field: SerializeField]
		public SkinCenterContainerView LoadingIndicator { get; private set; }

		[field: SerializeField]
		private NewContentIndicatorView NewContentIndicatorView { get; set; }

		public ISkinCenterItemContext ItemContext { get; private set; }

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnButtonClicked()
		{
		}

		void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
		{
		}

		public void SetModel(ISkinCenterItemContext itemContext, CharacterSexDescription sexData)
		{
		}

		private void ResolveIndicator(ISkinCenterItemContext itemContext)
		{
		}

		private void SetIcon(ISkinCenterItemContext itemContext, CharacterSexDescription sexData, out bool hasEmptyIcon)
		{
			hasEmptyIcon = default(bool);
		}

		private void SetSelected(bool value)
		{
		}

		private void SetConfirmed(bool value)
		{
		}

		private void SetActive(bool value)
		{
		}

		private void SetIndex(int index)
		{
		}

		private void ShowName(LocalizedString itemName)
		{
		}

		private void ShowCoinsCount(ISkinCenterItemContext itemContext)
		{
		}

		private void ShowNumbers(int ownedCount, int maxCount)
		{
		}

		private void HideNumbers()
		{
		}

		private void Update()
		{
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
