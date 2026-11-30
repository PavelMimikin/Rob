using System;
using Game.Battle.Target;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using UnityEngine;

namespace Game.Battle.EntityModel.Loot
{
	public class LootEntityView : MonoBehaviour
	{
		[Serializable]
		public class LodLootEntityView
		{
			[field: SerializeField]
			public MeshFilter MeshFilter { get; private set; }

			[field: SerializeField]
			public MeshRenderer MeshRenderer { get; private set; }

			[field: SerializeField]
			public int LodId { get; private set; }
		}

		[SerializeField]
		public Transform MarkerRoot;

		[SerializeField]
		public TargetObjectView TargetObjectView;

		[SerializeField]
		public Collider Collider;

		[field: SerializeField]
		public LodLootEntityView[] Lods { private get; set; }

		public void SetCustomize(CharacterBagViewDescription viewDescription)
		{
		}

		public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
		{
		}
	}
}
