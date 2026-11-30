using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Utils.InstancedRendering.Basic
{
	public class InstancedBatch
	{
		public const int MaxInstancesInBatch = 584;

		private static readonly int _instancedColor;

		private readonly MaterialPropertyBlock _materialPropertyBlock;

		private readonly List<Matrix4x4> _trs;

		private readonly List<Vector4> _colors;

		private Mesh _mesh;

		private Material _material;

		private Color _lodDebugColor;

		public Material Material
		{
			get
			{
				return null;
			}
		}

		public void SetupData(Mesh mesh, Material material, Color lodDebugColor)
		{
		}

		public void Draw(Camera camera, uint renderingLayerMask, ShadowCastingMode shadowCastingMode, bool isDepthPrePass)
		{
		}

		public void AddInstance(Matrix4x4 trs, Vector4 color)
		{
		}

		public void Clear()
		{
		}
	}
}
