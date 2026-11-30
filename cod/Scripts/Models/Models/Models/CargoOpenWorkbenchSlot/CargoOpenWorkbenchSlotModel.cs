using System.Runtime.CompilerServices;
using Models.Data.Settlement.CargoOpenWorkbench;
using Models.Models.PositionModel;
using Models.References.Cargo;
using Models.References.CargoOpenWorkbench;

namespace Models.Models.CargoOpenWorkbenchSlot
{
	public class CargoOpenWorkbenchSlotModel : ICargoWorkbenchSlotModel
	{
		private readonly CargoOpenWorkbenchSlotPublicData _data;

		[CompilerGenerated]
		private readonly CargoOpenWorkbenchSlotDescription _003CSlotDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPositionModel _003CInteractPositionModel_003Ek__BackingField;

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsOpen
		{
			get
			{
				return false;
			}
		}

		public CargoDescription CargoDescription
		{
			get
			{
				return null;
			}
		}

		public int CumulativePoints
		{
			get
			{
				return 0;
			}
		}

		public CargoOpenWorkbenchSlotDescription SlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotDescription_003Ek__BackingField;
			}
		}

		public IPositionModel InteractPositionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractPositionModel_003Ek__BackingField;
			}
		}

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
}
