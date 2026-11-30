using Game.Battle.Target;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.EntityModel.SettlementCash
{
	public class TaxCashView : MonoBehaviour
	{
		[field: SerializeField]
		public StateElementBase FullnessState { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform FirstLookMarkerRoot { get; private set; }

		[field: SerializeField]
		public int[] TaxCashPileSizeIntervals { get; private set; }

		public void SetState(int state)
		{
		}
	}
}
