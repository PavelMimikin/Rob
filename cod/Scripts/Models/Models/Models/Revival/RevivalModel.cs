using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Models.Utils.LinkedQueue;

namespace Models.Models.Revival
{
	public class RevivalModel
	{
		private readonly Dictionary<int, long> _revivalEndTsByReviveInitiator;

		private readonly ILinkedQueue<int> _reviveInitiators;

		private readonly IPrimitiveData<long> _reviveEndTs;

		public long ReviveEndTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public RevivalModel(IPrimitiveData<long> reviveEndTs)
		{
		}

		public void Start(int reviveInitiator, long endTs)
		{
		}

		public void Finish(int reviveInitiator)
		{
		}

		public void Interrupt(int reviveInitiator)
		{
		}
	}
}
