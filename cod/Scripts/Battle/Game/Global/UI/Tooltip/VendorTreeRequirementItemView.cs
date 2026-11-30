using Game.Battle.VendorTree;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.UI.Tooltip
{
	public class VendorTreeRequirementItemView : MonoBehaviour
	{
		[field: SerializeField]
		public GameObject Content { get; private set; }

		[field: SerializeField]
		public PointerButtonView PointerButtonView { get; private set; }

		[field: SerializeField]
		public InventoryIconView InventorySlotView { get; private set; }

		[field: SerializeField]
		public LineAndBackgroundRareView RareView { get; private set; }

		[field: SerializeField]
		public TextLabel<string, string, bool> ProgressLabel { get; private set; }

		[field: SerializeField]
		public EnumStateElement<VendorTreeItemView.ItemType> TypeState { get; private set; }
	}
}
