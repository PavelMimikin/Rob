using System.Collections.Generic;

namespace Game.Global.Inventory.Reveal.Models
{
	public interface IRevealContainerModel
	{
		int Slot { get; }

		int RevealingCount { get; set; }

		string this[int key] { get; set; }

		void IncrementSlot();

		bool ContainsKey(int key);

		bool Remove(int key);

		void Clear();

		Dictionary<int, string>.Enumerator GetEnumerator();
	}
}
