using System.Runtime.CompilerServices;
using Models.References.CargoExchangeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.Inventory;

namespace Models.References.CargoWorkbench
{
	public class CargoWorkbenchDescription
	{
		[CompilerGenerated]
		private readonly CargoOpenWorkbenchDescription _003COpenWorkbenchDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoExchangeWorkbenchDescription _003CExchangeWorkbenchDescription_003Ek__BackingField;

		public CargoOpenWorkbenchDescription OpenWorkbenchDescription
		{
			[CompilerGenerated]
			get
			{
				return _003COpenWorkbenchDescription_003Ek__BackingField;
			}
		}

		public bool IsOpenWorkbench
		{
			get
			{
				return false;
			}
		}

		public CargoExchangeWorkbenchDescription ExchangeWorkbenchDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CExchangeWorkbenchDescription_003Ek__BackingField;
			}
		}

		public bool IsExchangeWorkbench
		{
			get
			{
				return false;
			}
		}

		public CargoWorkbenchDescription(CargoOpenWorkbenchDescription openWorkbenchDescription)
		{
		}

		public CargoWorkbenchDescription(CargoExchangeWorkbenchDescription exchangeWorkbenchDescription)
		{
		}

		public InventoryItemDescription GetInventoryItem()
		{
			return null;
		}
	}
}
