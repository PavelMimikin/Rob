using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Rendering;
using UnityEngine.Splines.ExtrusionShapes;

namespace UnityEngine.Splines;

public static class SplineMesh
{
	public interface ISplineVertexData
	{
		Vector3 position { get; set; }

		Vector3 normal { get; set; }

		Vector2 texture { get; set; }
	}

	private struct VertexData : ISplineVertexData
	{
		public Vector3 position
		{
			[CompilerGenerated]
			readonly get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public Vector3 normal
		{
			[CompilerGenerated]
			readonly get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public Vector2 texture
		{
			[CompilerGenerated]
			readonly get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}
	}

	private const int k_SidesMin = 2;

	private const int k_SidesMax = 2084;

	private static readonly VertexAttributeDescriptor[] k_PipeVertexAttribs;

	private static readonly Circle s_DefaultShape;

	internal static bool s_IsConvex;

	private static bool s_IsConvexComputed;

	private static void ExtrudeRing<TSpline, TShape, TVertex>(TSpline spline, ExtrudeSettings<TShape> settings, int segment, NativeArray<TVertex> data, int start, bool uvsAreCaps = false) where TSpline : ISpline where TShape : IExtrudeShape where TVertex : struct, ISplineVertexData
	{
	}

	private static void ComputeIsConvex<TVertex>(NativeArray<TVertex> data, float3 normal, int start, int sideCount) where TVertex : struct, ISplineVertexData
	{
	}

	public static bool GetVertexAndIndexCount(int sides, int segments, bool capped, bool closed, bool closeRing, out int vertexCount, out int indexCount)
	{
		vertexCount = default;
		indexCount = default;
		return false;
	}

	public static void GetVertexAndIndexCount(int sides, int segments, bool capped, bool closed, Vector2 range, out int vertexCount, out int indexCount)
	{
		vertexCount = default;
		indexCount = default;
	}

	private static bool GetVertexAndIndexCount<T, K>(T spline, ExtrudeSettings<K> settings, out int vertexCount, out int indexCount) where T : ISpline where K : IExtrudeShape
	{
		vertexCount = default;
		indexCount = default;
		return false;
	}

	public static void Extrude<T>(T spline, Mesh mesh, float radius, int sides, int segments, bool capped = true) where T : ISpline
	{
	}

	public static void Extrude<T, K>(T spline, Mesh mesh, float radius, int segments, bool capped, K shape) where T : ISpline where K : IExtrudeShape
	{
	}

	public static void Extrude<T>(T spline, Mesh mesh, float radius, int sides, int segments, bool capped, float2 range) where T : ISpline
	{
	}

	public static void Extrude<T, K>(T spline, Mesh mesh, float radius, int segments, bool capped, float2 range, K shape) where T : ISpline where K : IExtrudeShape
	{
	}

	public static bool Extrude<T, K>(T spline, Mesh mesh, ExtrudeSettings<K> settings) where T : ISpline where K : IExtrudeShape
	{
		return false;
	}

	public static void Extrude<T>(IReadOnlyList<T> splines, Mesh mesh, float radius, int sides, float segmentsPerUnit, bool capped, float2 range) where T : ISpline
	{
	}

	internal static void Extrude<T, K>(IReadOnlyList<T> splines, Mesh mesh, ExtrudeSettings<K> settings, float segmentsPerUnit) where T : ISpline where K : IExtrudeShape
	{
	}

	public static void Extrude<TSplineType, TVertexType, TIndexType>(TSplineType spline, NativeArray<TVertexType> vertices, NativeArray<TIndexType> indices, float radius, int sides, int segments, bool capped, float2 range) where TSplineType : ISpline where TVertexType : struct, ISplineVertexData where TIndexType : struct
	{
	}

	private static void Extrude<TSplineType, TVertexType, TIndexType, TShapeType>(TSplineType spline, NativeArray<TVertexType> vertices, NativeArray<TIndexType> indices, ExtrudeSettings<TShapeType> settings, int vertexArrayOffset = 0, int indicesArrayOffset = 0) where TSplineType : ISpline where TVertexType : struct, ISplineVertexData where TIndexType : struct where TShapeType : IExtrudeShape
	{
	}

	private static void WindTris<T, K>(NativeArray<ushort> indices, T spline, ExtrudeSettings<K> settings, int vertexArrayOffset = 0, int indexArrayOffset = 0) where T : ISpline where K : IExtrudeShape
	{
	}

	private static void WindTris<T, K>(NativeArray<uint> indices, T spline, ExtrudeSettings<K> settings, int vertexArrayOffset = 0, int indexArrayOffset = 0) where T : ISpline where K : IExtrudeShape
	{
	}
}
