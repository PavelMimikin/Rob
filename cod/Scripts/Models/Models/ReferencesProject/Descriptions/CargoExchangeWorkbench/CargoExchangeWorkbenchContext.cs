using System.Numerics;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.Interact;

namespace Models.ReferencesProject.Descriptions.CargoExchangeWorkbench
{
	public class CargoExchangeWorkbenchContext
	{
		public Vector3 InteractPoint;

		public InteractDescription InteractDescription;

		public CollidersDescription Colliders;

		public Vector3 SpawnLootPoint;

		public OBB[] Obbs;
	}
}
