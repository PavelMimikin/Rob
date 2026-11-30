using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.EntityModel.Plot.PlanningBoard
{
	public class LocationPlanningBoardView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }
	}
}
