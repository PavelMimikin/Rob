using System.Numerics;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.Interact;

namespace Models.ReferencesProject.Descriptions.Shelving
{
	public class ShelvingContext
	{
		public Vector3 InteractPoint;

		public InteractDescription InteractDescription;

		public CollidersDescription Colliders;

		public OBB[] Obbs;

		public Vector3 SpawnLootPoint;
	}
}
