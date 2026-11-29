using Models.Data.Settlement.CargoOpenWorkbench;
using Models.Models.PositionModel;
using Models.References.Cargo;
using Models.References.CargoOpenWorkbench;

namespace Models.Models.CargoOpenWorkbenchSlot;

public class CargoOpenWorkbenchSlotModel : ICargoWorkbenchSlotModel
{
	private readonly CargoOpenWorkbenchSlotPublicData _data;

	public bool IsEmpty => false;

	public long EndTs => 0L;

	public bool IsOpen => false;

	public CargoDescription CargoDescription => null;

	public int CumulativePoints => 0;

	public CargoOpenWorkbenchSlotDescription SlotDescription { get; }

	public IPositionModel InteractPositionModel { get; }

	public CargoOpenWorkbenchSlotModel(CargoOpenWorkbenchSlotDescription slotDescription, CargoOpenWorkbenchSlotPublicData data, IPositionModel interactPositionModel)
	{
	}

	public void Start(long endTs, CargoDescription cargoDescription, int cumulativePoints)
	{
	}

	public void Open()
	{
	}

	public void Reset()
	{
	}

	public bool InProcess(long time)
	{
		return false;
	}
}
