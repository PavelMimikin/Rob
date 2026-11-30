using System.Collections.Generic;

namespace Game.Global.Inventory.Reveal.Models
{
	public class DummyRevealContainerModel : IRevealContainerModel
	{
		private static readonly Dictionary<int, string> Empty;

		public int Slot
		{
			get
			{
				return 0;
			}
		}

		public int RevealingCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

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
