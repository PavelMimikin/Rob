using System.Collections.Generic;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.EnumItem;

namespace Models.Models.OwnedClanConquestItemsModel
{
	public abstract class OwnedClanConquestItemsModel<TItem, TItemData> : IOwnedClanConquestItemsModel<TItem> where TItem : IEnumItem where TItemData : IData
	{
		protected readonly DictionaryData<TItem, TItemData> _data;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public IEnumerable<TItem> OwnedItems
		{
			get
			{
				return null;
			}
		}

		protected OwnedClanConquestItemsModel(DictionaryData<TItem, TItemData> data)
		{
		}

		public bool Contains(TItem description)
		{
			return false;
		}

		public void Add(TItem description)
		{
		}

		public void Remove(TItem description)
		{
		}

		public abstract int GetClanBattleStartOffsetIndex(TItem description);

		public abstract void ChangeClanBattleStartOffsetIndex(TItem description, int startOffsetIndex);

		public abstract int GetItemCashReward(TItem description);

		public abstract void SetItemCashReward(TItem description, int amount);

		public abstract void ClearItemCashReward(TItem description);
	}
}
