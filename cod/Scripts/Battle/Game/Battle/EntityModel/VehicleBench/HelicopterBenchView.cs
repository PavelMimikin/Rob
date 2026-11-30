using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class HelicopterBenchView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public Collider Collider { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }
	}
}
