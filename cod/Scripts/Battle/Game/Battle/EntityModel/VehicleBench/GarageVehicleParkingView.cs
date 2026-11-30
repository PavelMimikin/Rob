using UnityEngine;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class GarageVehicleParkingView : MonoBehaviour
	{
		[field: SerializeField]
		public Collider Collider { get; private set; }

		[field: SerializeField]
		public Transform MarkerParent { get; private set; }

		[field: SerializeField]
		public Transform TargetHintPosition { get; private set; }
	}
}
