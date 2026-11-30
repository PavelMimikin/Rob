using System.Collections.Generic;

namespace Game.Global.Inventory.Reveal.Models
{
	public class RevealContainerModel : IRevealContainerModel
	{
		private readonly Dictionary<int, string> _snapshot;

		public int Slot { get; private set; }

		public int RevealingCount { get; set; }

		public string this[int key]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal RevealContainerModel(Dictionary<int, string> snapshot)
		{
		}

		public void IncrementSlot()
		{
		}

		public bool ContainsKey(int key)
		{
			return false;
		}

		public bool Remove(int key)
		{
			return false;
		}

		public void Clear()
		{
		}

		public Dictionary<int, string>.Enumerator GetEnumerator()
		{
			return default(Dictionary<int, string>.Enumerator);
		}
	}
}
