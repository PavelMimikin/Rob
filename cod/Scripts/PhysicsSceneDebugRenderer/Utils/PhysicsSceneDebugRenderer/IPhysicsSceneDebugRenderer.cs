using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.BVHTree;
using Models.Physics.PhysicsBodies;
using Models.Physics.RegularGrid.Data;
using Models.Physics.Scene;
using UnityEngine;

namespace Utils.PhysicsSceneDebugRenderer
{
	public interface IPhysicsSceneDebugRenderer
	{
		void OnDrawGizmosPhysicsScene(PhysicsData data, [In][IsReadOnly] ref Vector3 pointOfViewPosition, float drawRadius, bool drawOnlyAABB, bool drawDisabledShots, bool drawDisabledGrenadeCollisions, bool drawOnlySleepState, Func<PhysicsBodyId, bool> runtimeBodiesFilter, Func<PhysicsBodyId, bool> bakedBodiesFilter, Dictionary<byte, Color> terrainSurfaceTypesColors, PhysicsSceneDebugColorMode colorMode = PhysicsSceneDebugColorMode.None);

		void OnDrawGizmosPhysicsSceneShapes(PhysicsData data);

		void OnDrawGizmosPhysicsSceneShapes(PhysicsData data, [In][IsReadOnly] ref Vector3 pointOfViewPosition, float drawRadius);

		void OnDrawGizmosBVHTree(BVHTreeData treeData, int level, Color internalColor, Color leafColor);

		void OnDrawGizmosBVHTreeNode(BVHTreeData treeData, int nodeId, Color color);

		void OnDrawGizmosBVHTreeLeafs(BVHTreeData treeData, Color color);

		void OnDrawGizmosRegularGridItems(PhysicsRegularGridData regularGridData, Color color);
	}
}
