using System.Collections.Generic;

namespace Game.Battle.NetStats.ConnectionStats;

public class ConnectionStatsModel
{
	public readonly int MaxCount;

	public readonly int MaxValue;

	public LinkedList<ConnectionState> States { get; }

	public void AddState(ConnectionState state)
	{
	}

	public void Clear()
	{
	}
}
