using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Entities.Plot
{
	public class PoopPileNodeView : MonoBehaviour
	{
		[field: SerializeField]
		public StateGroup PoopPileStateGroup { get; private set; }

		[field: SerializeField]
		public int[] PoopPileSizeIntervals { get; private set; }

		public void SetPoopPileCount(int count)
		{
		}
	}
}
