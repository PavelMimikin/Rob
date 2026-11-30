using TMPro;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Battle.HoldingCell
{
	public class HoldingCellTimerView : MonoBehaviour
	{
		[field: SerializeField]
		public TweenGroup OpenAnimation { get; private set; }

		[field: SerializeField]
		public TMP_Text TimerText { get; private set; }
	}
}
