using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.Entities.FurnitureLoot
{
	public class FurnitureLootView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		public Vector3 Position { get; private set; }

		public void SetPosition(Vector3 position)
		{
		}
	}
}
