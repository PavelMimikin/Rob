using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.LinkedQueue;

namespace Models.Models.SubscribeEntities
{
	public class SubscribeEntitiesModel
	{
		public const int Limit = 4;

		private readonly ILinkedQueue<int> _ids;

		[CompilerGenerated]
		private readonly HashSet<int> _003CAdded_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<int> _003CRemoved_003Ek__BackingField;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public int First
		{
			get
			{
				return 0;
			}
		}

		public IEnumerable<int> Entities
		{
			get
			{
				return null;
			}
		}

		public HashSet<int> Added
		{
			[CompilerGenerated]
			get
			{
				return _003CAdded_003Ek__BackingField;
			}
		}

		public HashSet<int> Removed
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoved_003Ek__BackingField;
			}
		}

		public bool Contains(int entityId)
		{
			return false;
		}

		public void Add(int entityId)
		{
		}

		public void Remove(int entityId)
		{
		}

		public void Clear()
		{
		}
	}
}
