using Game.Global.Inventory.Reveal.Views;
using Game.Global.UI;
using Models.References.Inventory;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.SkinCenter.View
{
	public class SkinCenterPackPreviewItemView : MonoBehaviour
	{
		[SerializeField]
		private Image _lockedBg;

		[SerializeField]
		private Image _confirmedMark;

		[SerializeField]
		private TextMeshProUGUI _priceText;

		[field: Space]
		[field: SerializeField]
		public ChosenCompositeButtonView ButtonView { get; private set; }

		[field: SerializeField]
		public EnumStateElement<RarityItem> RarityGradient { get; private set; }

		[field: SerializeField]
		public LoadingView LoadingView { get; private set; }

		[field: SerializeField]
		public InventoryItemCellShineFxView RevealShineFxView { get; private set; }

		public void SetPlacement(Vector2 size, float positionX)
		{
		}

		public void SetState(bool locked, bool confirmed)
		{
		}

		public void ShowPrice(Money value)
		{
		}

		public void HidePrice()
		{
		}
	}
}
