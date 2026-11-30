using System.Collections.Generic;
using System.Numerics;

namespace Game.Battle.EntityModel.BattleCharacter.Hit
{
	public class PredictHitsModel
	{
		private const long TimeDiff = 40L;

		private readonly LinkedList<CharacterHitData> _hits;

		private readonly Dictionary<long, LinkedListNode<CharacterHitData>> _nodes;

		public void Add(long tickIndex, int entityId, Vector3 positionDiff)
		{
		}

		public bool TryGet(int entityId, long tickIndex, out Vector3 positionDiff)
		{
			positionDiff = default(Vector3);
			return false;
		}

		private void Clear(long tickIndex)
		{
		}
	}
}
