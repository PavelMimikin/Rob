using System;
using System.Diagnostics;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.Utils.Terrain.Modifications
{
	public static class TerrainModificationsUtils
	{
		public static void CarveHole(PhysicsSceneModel physicsSceneModel, float positionX, float positionZ, float basisXX, float basisXZ, float basisZX, float basisZZ, float sizeX, float sizeZ)
		{
		}

		public static void ClearArea(PhysicsSceneModel physicsSceneModel, float positionX, float positionZ, float basisXX, float basisXZ, float basisZX, float basisZZ, float sizeX, float sizeZ)
		{
		}

		private static void ModifyTerrainSurfaceType(PhysicsSceneModel physicsSceneModel, PhysicsBodyId terrainBodyId, float positionX, float positionZ, float basisXX, float basisXZ, float basisZX, float basisZZ, float sizeX, float sizeZ, Func<byte, byte> calculateSurfaceTypeForPoint)
		{
		}

		[Conditional("DEVELOP")]
		private static void AssertModifyTerrainSurfaceTypeArgs(PhysicsSceneModel physicsSceneModel, PhysicsBodyId terrainBodyId, float positionX, float positionZ, float basisXX, float basisXZ, float basisZX, float basisZZ, float sizeX, float sizeZ)
		{
		}
	}
}
