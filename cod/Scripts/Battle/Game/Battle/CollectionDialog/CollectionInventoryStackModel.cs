using Models.References.Collection;

namespace Game.Battle.CollectionDialog
{
	public class CollectionInventoryStackModel
	{
		public CollectionItemSlotDescription CollectionItemSlotDescription { get; set; }

		public int HasCount { get; set; }

		public int NeedCount { get; set; }

		public void Unset()
		{
		}
	}
}
