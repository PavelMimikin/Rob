using System.Collections.Generic;
using Models.Models.DualDictionary;

namespace Game.Battle.NetStats.InputsStats;

public class InputsStatsModel
{
	public readonly int MaxCount;

	public readonly int MaxValue;

	private readonly IDualDictionary<long, LinkedListNode<(int, InputState)>> _nodes;

	public LinkedList<(int, InputState)> Inputs { get; }

	public void AddTickInput(long tickIndex, bool hasInput)
	{
	}

	public void ReceivedInput(long tickIndex, int bufferTime)
	{
	}

	public void Clear()
	{
	}
}
