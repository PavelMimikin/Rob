using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public static class EditorMaterials
	{
		private static bool isInitialized;

		private static bool isGeometryShadersSupported;

		public const string vertexShaderName = "Hidden/UModelerX/DrawVertex";

		public const string vertexGeometryShaderName = "Hidden/UModelerX/DrawVertexGeometry";

		public const string edgeShaderName = "Hidden/UModelerX/DrawEdge";

		public const string edgeGeometryShaderName = "Hidden/UModelerX/DrawEdgeGeometry";

		public const string normalLineShaderName = "Hidden/UModelerX/DrawNormalLine";

		public const string normalLineGeometryShaderName = "Hidden/UModelerX/DrawNormalLineGeometry";

		public const string faceShaderName = "Hidden/UModelerX/DrawFace";

		private static Material edgePickerMaterial;

		private static Material facePickerMaterial;

		private static Material vertexPickerMaterial;

		private static Shader vertexShader;

		private static Shader edgeShader;

		private static Shader normalLineShader;

		private static Shader faceShader;

		private static Material vertexShaderMaterial;

		private static Material edgeShaderMaterial;

		private static Material normalLineShaderMaterial;

		private static Material faceShaderMaterial;

		public const string uvVertexShaderName = "Hidden/UModelerX/DrawUVVertex";

		public const string uvVertexGeometryShaderName = "Hidden/UModelerX/DrawUVVertexGeometry";

		public const string uvEdgeShaderName = "Hidden/UModelerX/DrawUVEdge";

		public const string uvEdgeGeometryShaderName = "Hidden/UModelerX/DrawUVEdgeGeometry";

		public const string uvEdgePaintingShaderName = "Hidden/UModelerX/DrawUVEdgePainting";

		public const string uvEdgeGeometryPaintingShaderName = "Hidden/UModelerX/DrawUVEdgeGeometryPainting";

		public const string uvFaceShaderName = "Hidden/UModelerX/DrawUVFace";

		private static Shader uvVertexShader;

		private static Shader uvEdgeShader;

		private static Shader uvEdgePaintingShader;

		private static Shader uvFaceShader;

		private static Material uvVertexShaderMaterial;

		private static Material uvEdgeShaderMaterial;

		private static Material uvEdgePaintingShaderMaterial;

		private static Material uvFaceShaderMaterial;

		private static Material defaultMaterial;

		private static Material xRayMaterial;

		private static Material checkeredMaterial;

		private static Material rulerMaterial;

		private static Material backfaceMaterial;

		private static Material colorSpaceMaterial;

		private static Material colorPaintMaterial;

		private static Material paintPreviewMaterial;

		private static Material paintPreview2Material;

		private static Material sceneAIGeneratingMaterial;

		private static Material paintingCheckeredMaterial;

		public static bool GeometryShadersSupported
		{
			get
			{
				return false;
			}
		}

		internal static Material FacePickerMaterial
		{
			get
			{
				return null;
			}
		}

		internal static Material VertexPickerMaterial
		{
			get
			{
				return null;
			}
		}

		internal static Material EdgePickerMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material VertexShaderMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material EdgeShaderMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material FaceShaderMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material NormalLineShaderMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material UVVertexShaderMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material UVEdgeShaderMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material UVEdgePaintingShaderMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material UVFaceShaderMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material DefaultMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material XRayMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material CheckeredMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material PaintingCheckeredMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material RulerMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material BackfaceMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material ColorSpaceMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material ColorPaintMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material PaintPreviewMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material PaintPreview2Material
		{
			get
			{
				return null;
			}
		}

		public static Material SceneAIGeneratingMaterial
		{
			get
			{
				return null;
			}
		}

		private static void Init()
		{
		}

		private static void CheckAndLoad(Material material)
		{
		}

		private static void LoadMaterials()
		{
		}

		private static Material GetDefaultMaterial()
		{
			return null;
		}

		private static Material GetXRayMaterial()
		{
			return null;
		}

		private static Material GetBackfaceMaterial()
		{
			return null;
		}

		private static Material GetChecekeredMaterial()
		{
			return null;
		}

		private static Material GetRulerMaterial()
		{
			return null;
		}
	}
}
