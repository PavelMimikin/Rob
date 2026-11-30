using Game.Battle.Entities.Plot.VehicleBench;
using Game.Battle.Inventory;
using UI;
using UnityEngine;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class VehicleBenchDialogView : MonoBehaviour
	{
		public enum VehicleItemType
		{
			Unavailable = 0,
			Empty = 1,
			Available = 2,
			NotGarage = 3,
			None = 4
		}

		[field: SerializeField]
		public InventoryDialogHeaderView Header { get; private set; }

		[field: SerializeField]
		public TextLabel<int, int> CountBusy { get; private set; }

		[field: SerializeField]
		public VehicleBenchItemView[] VehicleBenchItems { get; private set; }

		public void ActivateVehicleItem(int amount)
		{
		}

		public void SetItemState(int index, VehicleItemType state)
		{
		}

		public void SetGlow(int index, bool isActive)
		{
		}
	}
}
