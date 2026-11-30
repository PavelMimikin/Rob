using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Game.Battle.NetStats.ConnectionStats
{
	public class ConnectionStatsModel
	{
		public readonly int MaxCount;

		public readonly int MaxValue;

		[CompilerGenerated]
		private readonly LinkedList<ConnectionState> _003CStates_003Ek__BackingField;

		public LinkedList<ConnectionState> States
		{
			[CompilerGenerated]
			get
			{
				return _003CStates_003Ek__BackingField;
			}
		}

		public void AddState(ConnectionState state)
		{
		}

		public void Clear()
		{
		}
	}
}
