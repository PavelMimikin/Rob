using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Models.DualDictionary;

namespace Game.Battle.NetStats.InputsStats
{
	public class InputsStatsModel
	{
		public readonly int MaxCount;

		public readonly int MaxValue;

		private readonly IDualDictionary<long, LinkedListNode<ValueTuple<int, InputState>>> _nodes;

		[CompilerGenerated]
		private readonly LinkedList<ValueTuple<int, InputState>> _003CInputs_003Ek__BackingField;

		public LinkedList<ValueTuple<int, InputState>> Inputs
		{
			[CompilerGenerated]
			get
			{
				return _003CInputs_003Ek__BackingField;
			}
		}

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
}
