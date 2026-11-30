using System.Collections.Generic;
using Models.Models.InventoryRevealId;

namespace Game.Global.Inventory.Reveal.Models
{
	public class InventoryRevealModel
	{
		private readonly int _capacity;

		internal readonly Queue<long> _queue;

		internal readonly Dictionary<long, IRevealContainerModel> _dictionary;

		public bool TryGetRevealModel(InventoryRevealIdModel revealIdModel, out IRevealContainerModel model)
		{
			model = null;
			return false;
		}

		public IRevealContainerModel SetOpenedRevealModel(InventoryRevealIdModel revealIdModel)
		{
			return null;
		}

		public IRevealContainerModel CreateRevealModel(Dictionary<int, string> snapshot, InventoryRevealIdModel revealIdModel)
		{
			return null;
		}

		public InventoryRevealModel(int capacity)
		{
		}
	}
}
