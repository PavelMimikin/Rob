using Game.Battle.Inventory;
using Game.Global.UI;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.Laptop.ShopBuy
{
	public class TraderCardView : MonoBehaviour
	{
		[SerializeField]
		private EnumStateElement<TraderCardState> _state;

		[SerializeField]
		private TextLabel<Money> _unlockPrice;

		[SerializeField]
		private ImageExtend _icon;

		[SerializeField]
		private Material _lockedIconMaterial;

		[SerializeField]
		private RectTransform _compositeTransform;

		[SerializeField]
		private Image _miniGrid;

		[field: SerializeField]
		public InventoryIconView IconView { get; private set; }

		[field: SerializeField]
		public LineAndBackgroundRareView RareView { get; private set; }

		[field: SerializeField]
		public InventoryItemCostView CostView { get; private set; }

		[field: SerializeField]
		public DraggableItemView DraggableItemView { get; private set; }

		[field: SerializeField]
		public PointerButtonView PointerButtonView { get; private set; }

		[field: SerializeField]
		public NewContentIndicatorView NewContentIndicatorView { get; private set; }

		public RectTransform CompositeParent
		{
			get
			{
				return null;
			}
		}

		public RectTransform BackgroundParent
		{
			get
			{
				return null;
			}
		}

		public void SetRect(Vector2 position, Vector2 size)
		{
		}

		public void ResetView()
		{
		}

		public void SetState(TraderCardState state)
		{
		}

		public void SetUnlockPrice(Money price)
		{
		}

		public void SetSize(InventoryItemCellsSize size)
		{
		}
	}
}
