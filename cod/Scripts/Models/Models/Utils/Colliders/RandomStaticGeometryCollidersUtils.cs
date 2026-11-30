using System;
using Models.Models.InitSteps;
using Models.Models.PhysicsScene;
using Models.References.RandomStaticGeometry;

namespace Models.Utils.Colliders
{
	public static class RandomStaticGeometryCollidersUtils
	{
		public static void CreateCollidersWithInitSteps(InitStepsModel initStepsModel, int groupScore, LocationRandomStaticGeometryDescription locationRandomStaticGeometryDescription, PhysicsSceneModel physicsSceneModel, Random random, bool forceMaxColliders)
		{
		}

		public static void CreateColliders(LocationRandomStaticGeometryDescription locationRandomStaticGeometryDescription, PhysicsSceneModel physicsSceneModel, Random random, bool forceMaxColliders)
		{
		}

		public static void CreateColliders(LocationRandomStaticGeometryDescription locationRandomStaticGeometryDescription, PhysicsSceneModel physicsSceneModel, Random random, bool forceMaxColliders, int[] groupItemIndices)
		{
		}

		private static int GetGroupItemIndex(RandomStaticGeometryGroupDescription groupDescription, Random random, bool forceMaxColliders)
		{
			return 0;
		}

		private static int GetGroupItemIndexWithMaxColliders(RandomStaticGeometryGroupItemDescription[] groupItems)
		{
			return 0;
		}

		private static int GetGroupItemCollidersCount(RandomStaticGeometryGroupItemDescription groupItemDescription)
		{
			return 0;
		}

		private static void CreateGroupItemColliders(PhysicsSceneModel physicsSceneModel, RandomStaticGeometryGroupItemDescription groupItemDescription)
		{
		}
	}
}
