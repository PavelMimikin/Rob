using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.Physics.Shapes.Data.Hull;
using Models.References.Colliders;
using UnityEngine;

namespace Utils.GizmosExtensions;

public static class GizmosShapesExtensions
{
	private static readonly Dictionary<byte, Color> _emptyTerrainSurfaceTypesColors;

	public static void DrawBox(in Vector3 position, in Quaternion orientation, float width, float height, float length, in Color color)
	{
	}

	public static void DrawBox(in Vector3 position, in Quaternion orientation, float width, float height, float length, in Color color)
	{
	}

	public static void DrawRoundedBox(in Vector3 position, in Quaternion orientation, float width, float height, float length, float roundRadius, in Color color)
	{
	}

	public static void DrawRoundedBox(in Vector3 position, in Quaternion orientation, float width, float height, float length, float roundRadius, in Color color)
	{
	}

	public static void DrawTriangle(in Vector3 worldPositionA, in Vector3 worldPositionB, in Vector3 worldPositionC, in Color color)
	{
	}

	public static void DrawTriangle(in Vector3 worldPositionA, in Vector3 worldPositionB, in Vector3 worldPositionC, in Color color)
	{
	}

	public static void DrawTriangle(in Vector3 position, in Quaternion orientation, in Vector3 localA, in Vector3 localB, in Vector3 localC, in Color color)
	{
	}

	public static void DrawTriangle(in Vector3 position, in Quaternion orientation, in Vector3 localA, in Vector3 localB, in Vector3 localC, in Color color)
	{
	}

	public static void DrawCapsule(in Vector3 position, in Quaternion orientation, float length, float radius, in Color color)
	{
	}

	public static void DrawCapsule(in Vector3 position, in Quaternion orientation, float length, float radius, in Color color)
	{
	}

	public static void DrawCapsule(in Vector3 position, in Vector3 up, float length, float radius, in Color color)
	{
	}

	public static void DrawCapsule(in Vector3 position, in Vector3 up, float length, float radius, in Color color)
	{
	}

	public static void DrawTerrain(in Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, in Color color, in Vector3 pointOfViewPosition, float drawRadius, Dictionary<byte, Color> terrainSurfaceTypesColors, bool fillSurfaceTypes = false)
	{
	}

	public static void DrawTerrain(in Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, in Color color, in Vector3 pointOfViewPosition, float drawRadius, Dictionary<byte, Color> terrainSurfaceTypesColors, bool fillSurfaceTypes = false)
	{
	}

	public static void DrawTerrain(in Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, in Color color, in Vector3 pointOfViewPosition, float drawRadius)
	{
	}

	public static void DrawTerrain(in Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, in Color color, in Vector3 pointOfViewPosition, float drawRadius)
	{
	}

	private static void DrawTerrainCell(in Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, int xIndex, int zIndex, Dictionary<byte, Color> terrainSurfaceTypesColors)
	{
	}

	private static bool IsTerrainCellHole(int verticesCountX, byte[] surfaceTypeData, int xIndex, int zIndex)
	{
		return false;
	}

	public static void DrawTerrainSurfaceType(in Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, in Vector3 pointOfViewPosition, float drawRadius, Dictionary<byte, Color> terrainSurfaceTypesColors)
	{
	}

	public static void DrawTerrainSurfaceType(in Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, in Vector3 pointOfViewPosition, float drawRadius, Dictionary<byte, Color> terrainSurfaceTypesColors)
	{
	}

	public static void DrawHull(in Vector3 position, in Quaternion orientation, in HullShapeData hull, in Color color)
	{
	}

	public static void DrawHull(in Vector3 position, in Quaternion orientation, in HullShapeData hull, in Color color)
	{
	}

	public static void DrawSphere(in Vector3 position, float radius, in Color color)
	{
	}

	public static void DrawSphere(in Vector3 position, float radius, in Color color)
	{
	}

	public static void DrawLine(in Vector3 from, in Vector3 to, in Color color)
	{
	}

	public static void DrawLine(in Vector3 from, in Vector3 to, in Color color)
	{
	}

	public static void DrawPlane(in Vector3 position, in Vector3 normal, float size, in Color color)
	{
	}

	public static void DrawPlane(in Vector3 position, in Vector3 normal, float size, in Color color)
	{
	}

	public static void DrawBasis(in Vector3 origin, in Quaternion orientation)
	{
	}

	public static void DrawBasis(in Vector3 origin, in Vector3 basisX, in Vector3 basisY, in Vector3 basisZ)
	{
	}

	public static void DrawBasis(in Vector3 origin, in Quaternion orientation)
	{
	}

	public static void DrawAABB(float minX, float minY, float minZ, float maxX, float maxY, float maxZ, in Color color, float extension)
	{
	}

	public static void DrawAABB(in AABB aabb, in Color color, float extension)
	{
	}

	public static void DrawAABB(in Vector3 position, float width, float height, float length, in Color color, float extension)
	{
	}

	public static void DrawAABB(in Vector3 position, float width, float height, float length, in Color color, float extension)
	{
	}

	public static void DrawColliders(CollidersDescription colliders, Matrix4x4 transformMatrix, Color color)
	{
	}
}
