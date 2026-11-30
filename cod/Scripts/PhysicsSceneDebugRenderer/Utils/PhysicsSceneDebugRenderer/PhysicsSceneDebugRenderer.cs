using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.BVHTree;
using Models.Physics.PhysicsBodies;
using Models.Physics.RegularGrid;
using Models.Physics.RegularGrid.Data;
using Models.Physics.RigidBodies.Data;
using Models.Physics.Scene;
using Models.Physics.Shapes.Data;
using Models.Physics.StaticShapes.Data;
using Models.Physics.Types;
using UnityEngine;

namespace Utils.PhysicsSceneDebugRenderer
{
	public class PhysicsSceneDebugRenderer : IPhysicsSceneDebugRenderer
	{
		private static readonly Color _bakedBodiesColor;

		private static readonly Color _staticColor;

		private static readonly Color _playerColor;

		private static readonly Color _dynamicColor;

		private static readonly Color _kinematicColor;

		private static readonly Color _disabledShotsColor;

		private static readonly Color _disabledGrenadeCollisionsColor;

		private static readonly Color _awakeBodiesColor;

		private static readonly Color _sleepBodiesColor;

		private readonly Dictionary<byte, Color> _defaultSurfaceTypesColors;

		private readonly IBVHTree _bvhTree;

		private readonly IPhysicsRegularGrid _regularGrid;

		private readonly List<int> _queryResult;

		public void OnDrawGizmosPhysicsScene(PhysicsData data, [In][IsReadOnly] ref Vector3 pointOfViewPosition, float drawRadius, bool drawOnlyAABB, bool drawDisabledShots, bool drawDisabledGrenadeCollisions, bool drawOnlySleepState, Func<PhysicsBodyId, bool> runtimeBodiesFilter, Func<PhysicsBodyId, bool> bakedBodiesFilter, Dictionary<byte, Color> terrainSurfaceTypesColors, PhysicsSceneDebugColorMode colorMode = PhysicsSceneDebugColorMode.None)
		{
		}

		public void OnDrawGizmosPhysicsSceneShapes(PhysicsData data)
		{
		}

		public void OnDrawGizmosPhysicsSceneShapes(PhysicsData data, [In][IsReadOnly] ref Vector3 pointOfViewPosition, float drawRadius)
		{
		}

		public static void DrawBakedBody(PhysicsData data, PhysicsBodyId bodyId, bool drawOnlyAABB, bool drawDisabledShots, bool drawDisabledGrenadeCollisions, bool drawOnlySleepState, Func<PhysicsBodyId, bool> filter, PhysicsSceneDebugColorMode colorMode = PhysicsSceneDebugColorMode.None)
		{
		}

		public static void DrawRuntimeBody(PhysicsData data, [In][IsReadOnly] ref Vector3 pointOfViewPosition, float drawRadius, PhysicsBodyId bodyId, bool drawOnlyAABB, bool drawDisabledShots, bool drawDisabledGrenadeCollisions, bool drawOnlySleepState, Func<PhysicsBodyId, bool> filter, Dictionary<byte, Color> terrainSurfaceTypesColors, PhysicsSceneDebugColorMode colorMode = PhysicsSceneDebugColorMode.None)
		{
		}

		private static void DrawRuntimeBodyShapes(PhysicsData data, PhysicsBodyId bodyId, ref RigidBodyData body, [In][IsReadOnly] ref Color color, [In][IsReadOnly] ref Vector3 pointOfViewPosition, float drawRadius, Dictionary<byte, Color> terrainSurfaceTypesColors, PhysicsSceneDebugColorMode colorMode = PhysicsSceneDebugColorMode.None)
		{
		}

		private static void DrawBakedBodyShape(PhysicsStaticShapesData data, StaticShapeType shapeType, int shapeId, Color color, int bodyType, PhysicsSceneDebugColorMode colorMode)
		{
		}

		private static void DrawRuntimeBodyShape(PhysicsShapesData data, [In][IsReadOnly] ref Vector3 shapePosition, [In][IsReadOnly] ref Quaternion shapeOrientation, ShapeType shapeType, int shapeId, Color color, [In][IsReadOnly] ref Vector3 pointOfViewPosition, float drawRadius, Dictionary<byte, Color> terrainSurfaceTypesColors, PhysicsSceneDebugColorMode colorMode = PhysicsSceneDebugColorMode.None, int bodyType = 0)
		{
		}

		public static Color GetDebugColor(PhysicsSceneDebugColorMode mode, int bodyType, int hitType, Color defaultColor)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}

		public void OnDrawGizmosBVHTree(BVHTreeData treeData, int level, Color internalColor, Color leafColor)
		{
		}

		public void OnDrawGizmosBVHTreeNode(BVHTreeData treeData, int nodeId, Color color)
		{
		}

		public void OnDrawGizmosBVHTreeLeafs(BVHTreeData treeData, Color color)
		{
		}

		public void OnDrawGizmosRegularGridItems(PhysicsRegularGridData regularGridData, Color color)
		{
		}

		void IPhysicsSceneDebugRenderer.OnDrawGizmosPhysicsScene(PhysicsData data, [In][IsReadOnly] ref Vector3 pointOfViewPosition, float drawRadius, bool drawOnlyAABB, bool drawDisabledShots, bool drawDisabledGrenadeCollisions, bool drawOnlySleepState, Func<PhysicsBodyId, bool> runtimeBodiesFilter, Func<PhysicsBodyId, bool> bakedBodiesFilter, Dictionary<byte, Color> terrainSurfaceTypesColors, PhysicsSceneDebugColorMode colorMode)
		{
		}

		void IPhysicsSceneDebugRenderer.OnDrawGizmosPhysicsSceneShapes(PhysicsData data, [In][IsReadOnly] ref Vector3 pointOfViewPosition, float drawRadius)
		{
		}
	}
}
