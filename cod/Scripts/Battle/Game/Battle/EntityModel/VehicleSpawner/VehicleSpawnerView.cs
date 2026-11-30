using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.EntityModel.VehicleSpawner
{
	public class VehicleSpawnerView : MonoBehaviour
	{
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }
	}
}
