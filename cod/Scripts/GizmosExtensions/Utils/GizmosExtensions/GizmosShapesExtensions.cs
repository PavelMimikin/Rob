using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;
using Models.Physics.Shapes.Data.Hull;
using Models.References.Colliders;
using UnityEngine;

namespace Utils.GizmosExtensions
{
	public static class GizmosShapesExtensions
	{
		private static readonly Dictionary<byte, Color> _emptyTerrainSurfaceTypesColors;

		public static void DrawBox([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float width, float height, float length, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawBox([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float width, float height, float length, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawRoundedBox([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float width, float height, float length, float roundRadius, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawRoundedBox([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float width, float height, float length, float roundRadius, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawTriangle([In][IsReadOnly] ref Vector3 worldPositionA, [In][IsReadOnly] ref Vector3 worldPositionB, [In][IsReadOnly] ref Vector3 worldPositionC, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawTriangle([In][IsReadOnly] ref Vector3 worldPositionA, [In][IsReadOnly] ref Vector3 worldPositionB, [In][IsReadOnly] ref Vector3 worldPositionC, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawTriangle([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, [In][IsReadOnly] ref Vector3 localA, [In][IsReadOnly] ref Vector3 localB, [In][IsReadOnly] ref Vector3 localC, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawTriangle([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, [In][IsReadOnly] ref Vector3 localA, [In][IsReadOnly] ref Vector3 localB, [In][IsReadOnly] ref Vector3 localC, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawCapsule([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float length, float radius, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawCapsule([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float length, float radius, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawCapsule([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Vector3 up, float length, float radius, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawCapsule([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Vector3 up, float length, float radius, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawTerrain([In][IsReadOnly] ref Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, [In][IsReadOnly] ref Color color, [In][IsReadOnly] ref Vector3 pointOfViewPosition, float drawRadius, Dictionary<byte, Color> terrainSurfaceTypesColors, bool fillSurfaceTypes = false)
		{
		}

		public static void DrawTerrain([In][IsReadOnly] ref Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, [In][IsReadOnly] ref Color color, [In][IsReadOnly] ref Vector3 pointOfViewPosition, float drawRadius, Dictionary<byte, Color> terrainSurfaceTypesColors, bool fillSurfaceTypes = false)
		{
		}

		public static void DrawTerrain([In][IsReadOnly] ref Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, [In][IsReadOnly] ref Color color, [In][IsReadOnly] ref Vector3 pointOfViewPosition, float drawRadius)
		{
		}

		public static void DrawTerrain([In][IsReadOnly] ref Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, [In][IsReadOnly] ref Color color, [In][IsReadOnly] ref Vector3 pointOfViewPosition, float drawRadius)
		{
		}

		private static void DrawTerrainCell([In][IsReadOnly] ref Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, int xIndex, int zIndex, Dictionary<byte, Color> terrainSurfaceTypesColors)
		{
		}

		private static bool IsTerrainCellHole(int verticesCountX, byte[] surfaceTypeData, int xIndex, int zIndex)
		{
			return false;
		}

		public static void DrawTerrainSurfaceType([In][IsReadOnly] ref Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, [In][IsReadOnly] ref Vector3 pointOfViewPosition, float drawRadius, Dictionary<byte, Color> terrainSurfaceTypesColors)
		{
		}

		public static void DrawTerrainSurfaceType([In][IsReadOnly] ref Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, [In][IsReadOnly] ref Vector3 pointOfViewPosition, float drawRadius, Dictionary<byte, Color> terrainSurfaceTypesColors)
		{
		}

		public static void DrawHull([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, [In][IsReadOnly] ref HullShapeData hull, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawHull([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, [In][IsReadOnly] ref HullShapeData hull, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawSphere([In][IsReadOnly] ref Vector3 position, float radius, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawSphere([In][IsReadOnly] ref Vector3 position, float radius, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawLine([In][IsReadOnly] ref Vector3 from, [In][IsReadOnly] ref Vector3 to, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawLine([In][IsReadOnly] ref Vector3 from, [In][IsReadOnly] ref Vector3 to, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawPlane([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Vector3 normal, float size, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawPlane([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Vector3 normal, float size, [In][IsReadOnly] ref Color color)
		{
		}

		public static void DrawBasis([In][IsReadOnly] ref Vector3 origin, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public static void DrawBasis([In][IsReadOnly] ref Vector3 origin, [In][IsReadOnly] ref Vector3 basisX, [In][IsReadOnly] ref Vector3 basisY, [In][IsReadOnly] ref Vector3 basisZ)
		{
		}

		public static void DrawBasis([In][IsReadOnly] ref Vector3 origin, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public static void DrawAABB(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, [In][IsReadOnly] ref Color color, float extension)
		{
		}

		public static void DrawAABB([In][IsReadOnly] ref AABB aabb, [In][IsReadOnly] ref Color color, float extension)
		{
		}

		public static void DrawAABB([In][IsReadOnly] ref Vector3 position, float width, float height, float length, [In][IsReadOnly] ref Color color, float extension)
		{
		}

		public static void DrawAABB([In][IsReadOnly] ref Vector3 position, float width, float height, float length, [In][IsReadOnly] ref Color color, float extension)
		{
		}

		public static void DrawColliders(CollidersDescription colliders, Matrix4x4 transformMatrix, Color color)
		{
		}
	}
}
