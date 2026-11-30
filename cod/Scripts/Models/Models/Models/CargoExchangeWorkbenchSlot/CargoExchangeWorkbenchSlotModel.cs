using System.Runtime.CompilerServices;
using Models.Data.Settlement.CargoExchangeWorkbench;
using Models.References.Cargo;
using Models.References.CargoExchangeWorkbench;

namespace Models.Models.CargoExchangeWorkbenchSlot
{
	public class CargoExchangeWorkbenchSlotModel : ICargoWorkbenchSlotModel
	{
		private readonly CargoExchangeWorkbenchSlotData _data;

		[CompilerGenerated]
		private readonly CargoExchangeWorkbenchSlotDescription _003CSlotDescription_003Ek__BackingField;

		public CargoExchangeWorkbenchSlotDescription SlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotDescription_003Ek__BackingField;
			}
		}

		public bool IsEmpty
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

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public int CumulativePoints
		{
			get
			{
				return 0;
			}
		}

		public bool IsCargoExchanged
		{
			get
			{
				return false;
			}
		}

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
}
