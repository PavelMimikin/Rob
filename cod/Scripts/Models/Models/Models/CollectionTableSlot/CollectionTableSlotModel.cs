using System.Runtime.CompilerServices;
using Models.Data.Settlement;
using Models.Models.PrimitiveModel;
using Models.References.Collection;

namespace Models.Models.CollectionTableSlot
{
	public class CollectionTableSlotModel
	{
		private readonly CollectionTableSlotDescription _collectionTableSlotDescription;

		private readonly CollectionTableSlotData _data;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CRefreshCooldownEndTs_003Ek__BackingField;

		public CollectionDescription Collection
		{
			get
			{
				return null;
			}
		}

		public IPrimitiveModel<long> RefreshCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRefreshCooldownEndTs_003Ek__BackingField;
			}
		}

		public CollectionTableSlotModel(CollectionTableSlotDescription collectionTableSlotDescription, CollectionTableSlotData data)
		{
		}

		public void AddItem(CollectionItemSlotDescription itemSlotDescription, int count)
		{
		}

		public bool CanPackCollection()
		{
			return false;
		}

		public int GetItemCount(CollectionItemSlotDescription itemSlotDescription)
		{
			return 0;
		}

		public void SetCollection(CollectionDescription collectionDescription)
		{
		}

		public void ClearItems()
		{
		}

		public CollectionDescription GetNextCollection()
		{
			return null;
		}

		public void SetLastSelectedCollection(CollectionDescription collectionDescription)
		{
		}

		public void ClearCollectionSlot()
		{
		}

		public void BackupCollectionTableSlot(CollectionSlotData collectionDescriptionBackupModel)
		{
		}

		public void RestoreCollectionTableSlot(CollectionSlotData collectionDescriptionBackupModel)
		{
		}
	}
}
