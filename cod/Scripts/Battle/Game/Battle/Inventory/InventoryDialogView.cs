using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Inventory
{
	public abstract class InventoryDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public InventoryUiView UIView { get; private set; }

		[field: SerializeField]
		public RectTransform InventoryBorder { get; private set; }

		[field: SerializeField]
		public EnumStateElement<InventoryDialogType> DialogState { get; private set; }

		[field: SerializeField]
		public InventoryDialogHeaderView Header { get; private set; }
	}
}
