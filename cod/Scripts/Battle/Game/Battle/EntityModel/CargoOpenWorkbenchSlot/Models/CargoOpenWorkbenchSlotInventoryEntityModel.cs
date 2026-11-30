using System.Runtime.CompilerServices;
using Models.Models.CargoOpenWorkbenchSlotEntityInventory;

namespace Game.Battle.EntityModel.CargoOpenWorkbenchSlot.Models
{
	public class CargoOpenWorkbenchSlotInventoryEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly CargoOpenWorkbenchSlotEntityInventoryModel _003CServerModel_003Ek__BackingField;

		public CargoOpenWorkbenchSlotEntityInventoryModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchSlotInventoryEntityModel(int id, CargoOpenWorkbenchSlotEntityInventoryModel serverModel)
			: base(0)
		{
		}
	}
}
