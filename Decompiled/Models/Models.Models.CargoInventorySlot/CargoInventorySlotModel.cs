using Models.Data;
using Models.References.Cargo;
using Models.References.CargoInventory;

namespace Models.Models.CargoInventorySlot;

public class CargoInventorySlotModel
{
	private readonly CargoData _cargo;

	public CargoInventorySlotDescription Description { get; }

	public bool IsEmpty => false;

	public CargoDescription Cargo => null;

	public int CumulativePoints
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public CargoInventorySlotModel(CargoInventorySlotDescription description, CargoData cargo)
	{
	}

	public (CargoDescription, int) Get()
	{
		return default;
	}

	public void Set(CargoDescription cargo, int cumulativePoints)
	{
	}

	public void Unset()
	{
	}
}
