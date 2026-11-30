using Game.Global.Car;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.UI.Tooltip
{
	public class TooltipVehicleView : MonoBehaviour
	{
		public enum VehiclePart
		{
			Fwd = 0,
			Rwd = 1,
			Awd = 2,
			Hood = 3,
			Trunk = 4,
			Undercarriage = 5
		}

		[Header("Horizontal Characteristics")]
		[SerializeField]
		private GameObject _characteristicContentHorizontal;

		[SerializeField]
		private TextLabel<int> _cargoCountHorizontal;

		[SerializeField]
		private TextLabel<int> _inventoryCellCountHorizontal;

		[SerializeField]
		private GameObject _cargoHorizontalContainer;

		[SerializeField]
		private GameObject _inventoryHorizontalContainer;

		[Header("Vertical Characteristics")]
		[SerializeField]
		private GameObject _characteristicContentVertical;

		[SerializeField]
		private TextLabel<int, int> _cargoCountVertical;

		[SerializeField]
		private TextLabel<int, int> _inventoryCellCountVertical;

		[SerializeField]
		private TextLabel<int, int> _seatCountVertical;

		[SerializeField]
		private GameObject _cargoVerticalContainer;

		[SerializeField]
		private GameObject _inventoryVerticalContainer;

		[SerializeField]
		private GameObject _seatVerticalContainer;

		[SerializeField]
		private GameObject[] _cargoModules;

		[SerializeField]
		private GameObject[] _inventoryModules;

		[Header("Other")]
		[SerializeField]
		public EnumStateElement<VehiclePart> _wheelDrive;

		[SerializeField]
		private GameObject _panel;

		[SerializeField]
		private GameObject _maxSpeed;

		[SerializeField]
		private GameObject _characteristic;

		[SerializeField]
		private CharacteristicBarView _speedBar;

		[SerializeField]
		private CharacteristicBarView _handlingBar;

		[SerializeField]
		private CharacteristicBarView _accelerationBar;

		public void ShowStats(VehicleCharacteristicTooltipData characteristics)
		{
		}

		private void ShowHorizontalStats(int cargo, int inventory)
		{
		}

		private void ShowVerticalStats(int cargo, int maxCargo, int inventory, int maxInventory, int seats, int maxSeats, int cargoModules, int inventoryModules)
		{
		}

		public void Show(float speed, float handling, float acceleration)
		{
		}

		public void Hide()
		{
		}

		public void ShowDrive(WheelDrive wheelDrive)
		{
		}

		public void ShowDrive(VehiclePart vehiclePart)
		{
		}

		public void HideWheelDrive()
		{
		}
	}
}
