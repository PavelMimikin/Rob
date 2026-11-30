using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.EntityModel.CargoSeller
{
	public class CargoSellerView : MonoBehaviour
	{
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public Transform MarkerTransform { get; private set; }
	}
}
