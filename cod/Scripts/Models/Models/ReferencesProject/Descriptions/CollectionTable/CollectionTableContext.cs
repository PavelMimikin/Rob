using System.Numerics;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.Interact;

namespace Models.ReferencesProject.Descriptions.CollectionTable
{
	public class CollectionTableContext
	{
		public Vector3 InteractPoint;

		public InteractDescription InteractDescription;

		public Vector3 RewardPoint;

		public Vector3 RewardInteractPoint;

		public CollidersDescription Colliders;

		public OBB[] Obbs;

		public Vector3 SpawnLootPoint;
	}
}
