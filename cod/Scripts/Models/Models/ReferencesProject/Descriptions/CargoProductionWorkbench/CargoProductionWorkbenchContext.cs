using System.Numerics;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.Interact;

namespace Models.ReferencesProject.Descriptions.CargoProductionWorkbench
{
	public class CargoProductionWorkbenchContext
	{
		public CollidersDescription Colliders;

		public Vector3 InteractPoint;

		public InteractDescription InputInteractDescription;

		public Vector3[] InteractPointSlots;

		public Vector3 SpawnLootPoint;

		public OBB[] Obbs;
	}
}
