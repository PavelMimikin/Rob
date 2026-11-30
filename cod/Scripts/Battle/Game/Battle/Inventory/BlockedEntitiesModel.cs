using System;
using System.Collections.Generic;

namespace Game.Battle.Inventory
{
	public class BlockedEntitiesModel
	{
		private readonly Dictionary<int, byte> _entities;

		private readonly Queue<ValueTuple<long, int>> _timeline;

		public long Peek
		{
			get
			{
				return 0L;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public bool IsBlocked(int entityId)
		{
			return false;
		}

		public void AddBlock(int entityId)
		{
		}

		public void RemoveBlock(int entityId)
		{
		}

		public void RemoveBlockByTime(long tickIndex, int entityId)
		{
		}

		public void Dequeue()
		{
		}
	}
}
