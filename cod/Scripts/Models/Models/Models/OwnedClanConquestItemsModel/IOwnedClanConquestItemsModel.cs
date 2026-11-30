using System.Collections.Generic;

namespace Models.Models.OwnedClanConquestItemsModel
{
	public interface IOwnedClanConquestItemsModel<T>
	{
		int Count { get; }

		IEnumerable<T> OwnedItems { get; }

		bool Contains(T description);

		void Add(T description);

		void Remove(T description);

		int GetClanBattleStartOffsetIndex(T description);

		void ChangeClanBattleStartOffsetIndex(T description, int startOffsetIndex);

		int GetItemCashReward(T description);

		void SetItemCashReward(T description, int amount);

		void ClearItemCashReward(T description);
	}
}
