using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class SelectionSnapshot
	{
		public int layerId;

		public string channel;

		public List<Vector2> polygonPoints;

		public byte[] baseBytes;

		public byte[] contentBytes;

		public byte[] maskPixels;

		[NonSerialized]
		public RenderTexture baseRT;

		[NonSerialized]
		public RenderTexture contentRT;

		[NonSerialized]
		public RenderTexture maskRT;

		[NonSerialized]
		private Texture2D maskCache;

		public Vector2 offsetUV;

		public float rotation;

		public Vector2 center;

		public Vector2 scale;

		public Vector2 anchor;

		public Vector2[] quadCorners;

		public Matrix4x4 contentToWorld;

		public Matrix4x4 ContentToWorld
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Matrix4x4);
			}
		}

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public bool HasTransform
		{
			get
			{
				return false;
			}
		}

		public static SelectionSnapshot Empty
		{
			get
			{
				return null;
			}
		}

		public static Matrix4x4 MakeTranslation2D(Vector2 t)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}

		public static Matrix4x4 MakeRotation2D(float rad, Vector2 pivot)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}

		public static Matrix4x4 MakeScale2D(Vector2 scale, Vector2 pivot)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}

		public static Matrix4x4 MakeShear2D(float shearX, float shearY, Vector2 pivot)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}

		public static Matrix4x4 ComputeHomography(Vector2[] src, Vector2[] dst)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}

		private static float[] SolveLinearSystem8x8(float[] A, float[] b)
		{
			return null;
		}

		public static Matrix4x4 OldParamsToMatrix(Vector2 offsetUV, Vector2 center, Vector2 anchor, float rotation, Vector2 scale)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}

		public SelectionSnapshot()
		{
		}

		public SelectionSnapshot(List<Vector2> polygonPoints)
		{
		}

		public void Clear()
		{
		}

		public void ClearTextureCache()
		{
		}

		public void ReleaseRT()
		{
		}

		public void ReleaseContentRT()
		{
		}

		public void ReleaseMaskRT()
		{
		}

		public bool ContainsPoint(Vector2 point)
		{
			return false;
		}

		private bool ContainsPointViaMask(Vector2 point)
		{
			return false;
		}

		private void EnsureCpuMaskCache()
		{
		}

		private static bool IsPointInPolygon(Vector2 point, List<Vector2> polygon)
		{
			return false;
		}

		public Rect GetBounds()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Rect);
		}

		public Vector2 GetBoundsCenter()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public SelectionSnapshot Clone(bool includeBytes = true)
		{
			return null;
		}

		public void ResetTransform()
		{
		}

		public bool IsValid(int lid, string ch)
		{
			return false;
		}

		public static byte[] CombineMaskBytesAdd(byte[] current, byte[] newMask, int width, int height)
		{
			return null;
		}

		public static byte[] CombineMaskBytesAdd(byte[] current, byte[] newMask, int resolution)
		{
			return null;
		}

		public static byte[] CombineMaskBytesSubtract(byte[] current, byte[] newMask, int width, int height)
		{
			return null;
		}

		public static byte[] CombineMaskBytesSubtract(byte[] current, byte[] newMask, int resolution)
		{
			return null;
		}

		public static byte[] InvertMaskBytes(byte[] pixels, int width, int height)
		{
			return null;
		}

		public static byte[] InvertMaskBytes(byte[] pixels, int resolution)
		{
			return null;
		}

		public static List<Vector2> GetMaskBoundingBoxPolygon(byte[] pixels, int width, int height)
		{
			return null;
		}

		public static List<Vector2> GetMaskBoundingBoxPolygon(byte[] pixels, int resolution)
		{
			return null;
		}
	}
}
