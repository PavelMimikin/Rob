using Game.Battle.Inventory;
using Game.Global.UI;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Battle.VendorTree
{
	public class VendorTreeItemView : MonoBehaviour
	{
		public enum UnlockState
		{
			Locked = 0,
			Available = 1,
			Passed = 2,
			BlockedByImprisonmentYears = 3
		}

		public enum TierState
		{
			HasTier = 0,
			Empty = 1
		}

		public enum ItemType
		{
			Default = 0,
			Weapon = 1,
			Handgun = 2
		}

		private RectTransform _rectTransform;

		[field: SerializeField]
		public CompositeButtonView Button { get; private set; }

		[field: SerializeField]
		public InventoryIconView Icon { get; private set; }

		[field: SerializeField]
		public InventorySlotGlowView Selection { get; private set; }

		[field: SerializeField]
		public EnumStateElement<UnlockState> IconState { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ItemType> TypeState { get; private set; }

		[field: SerializeField]
		public EnumStateElement<TierState> TierStateElement { get; private set; }

		[field: SerializeField]
		public RectTransform TopPort { get; private set; }

		[field: SerializeField]
		public RectTransform BottomPort { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent Tier { get; private set; }

		[field: SerializeField]
		public NewContentIndicatorView NewIndicator { get; private set; }

		[field: SerializeField]
		public float TooltipMarginScale { get; private set; }

		public RectTransform RectTransform
		{
			get
			{
				return null;
			}
		}
	}
}
