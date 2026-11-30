using System.Collections.Generic;
using Models.Utils.Pool;

namespace ClientCore.BattleIncomingPackets.Model
{
	public class BattleDataPacketsModel<T> : IBattleDataPacketsModel<T> where T : class
	{
		private class RequestNode
		{
			public T Item;

			public long Tick;

			public readonly HashSet<long> NextNodes;

			public RequestNode ParentNode;

			public bool IsReachable;

			public void Reset()
			{
			}
		}

		private readonly IPool<RequestNode> _requestNodesPool;

		private readonly HashSet<long> _leaves;

		private readonly Dictionary<long, RequestNode> _nodes;

		private readonly List<long> _toRemove;

		public void AddWhole(T item, long tick)
		{
		}

		public void AddDiff(long currentTick, T item, long fromTick, long toTick)
		{
		}

		private RequestNode CreateNode(long tick)
		{
			return null;
		}

		private void SetReachable(RequestNode node)
		{
		}

		public void CleanUp(long currentTick)
		{
		}

		private void RemovePreviousNodes(RequestNode node)
		{
		}

		private void RemoveNextNodes(RequestNode node)
		{
		}

		public void GetPackets(List<T> result)
		{
		}
	}
}
