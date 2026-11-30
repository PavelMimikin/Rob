using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.EntityModel.Plot
{
	public class LaptopView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }
	}
}
