using Models.References.LootObject;

namespace Models.Models.LootObjectModel
{
	public interface ILootObjectModel
	{
		bool IsTaken { get; }

		LootObjectItemDescription Item { get; }

		void Take();

		void Reset();
	}
}
