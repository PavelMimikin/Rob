using Models.Data.Settlement.CargoExchangeWorkbench;
using Models.References.Cargo;
using Models.References.CargoExchangeWorkbench;

namespace Models.Models.CargoExchangeWorkbenchSlot;

public class CargoExchangeWorkbenchSlotModel : ICargoWorkbenchSlotModel
{
	private readonly CargoExchangeWorkbenchSlotData _data;

	public CargoExchangeWorkbenchSlotDescription SlotDescription { get; }

	public bool IsEmpty => false;

	public CargoDescription CargoDescription => null;

	public long EndTs => 0L;

	public int CumulativePoints => 0;

	public bool IsCargoExchanged => false;

	public CargoExchangeWorkbenchSlotModel(CargoExchangeWorkbenchSlotDescription description, CargoExchangeWorkbenchSlotData data)
	{
	}

	public void Start(CargoDescription cargo, long endTs, int cumulativePoints)
	{
	}

	public void ExchangeCargo(CargoDescription cargo, int cumulativePoints)
	{
	}

	public void Reset()
	{
	}

	public bool CanExchangeCargo(long now)
	{
		return false;
	}

	public bool InProcess(long time)
	{
		return false;
	}
}
