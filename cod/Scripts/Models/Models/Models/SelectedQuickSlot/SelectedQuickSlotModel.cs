using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Models.SelectedQuickSlot
{
	public class SelectedQuickSlotModel
	{
		private readonly IPrimitiveData<QuickSlotDescription> _selectedQuickSlot;

		public QuickSlotDescription Slot
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool ItemChanged { get; set; }

		public SelectedQuickSlotModel(IPrimitiveData<QuickSlotDescription> selectedQuickSlot)
		{
		}
	}
}
