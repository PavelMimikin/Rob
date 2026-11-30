using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.Entities.BuildingLoot
{
	public class BuildingLootView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }
	}
}
