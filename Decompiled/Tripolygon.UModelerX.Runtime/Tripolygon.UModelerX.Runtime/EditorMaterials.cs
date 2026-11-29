using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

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

	public static bool GeometryShadersSupported => false;

	internal static Material FacePickerMaterial => null;

	internal static Material VertexPickerMaterial => null;

	internal static Material EdgePickerMaterial => null;

	public static Material VertexShaderMaterial => null;

	public static Material EdgeShaderMaterial => null;

	public static Material FaceShaderMaterial => null;

	public static Material NormalLineShaderMaterial => null;

	public static Material UVVertexShaderMaterial => null;

	public static Material UVEdgeShaderMaterial => null;

	public static Material UVEdgePaintingShaderMaterial => null;

	public static Material UVFaceShaderMaterial => null;

	public static Material DefaultMaterial => null;

	public static Material XRayMaterial => null;

	public static Material CheckeredMaterial => null;

	public static Material PaintingCheckeredMaterial => null;

	public static Material RulerMaterial => null;

	public static Material BackfaceMaterial => null;

	public static Material ColorSpaceMaterial => null;

	public static Material ColorPaintMaterial => null;

	public static Material PaintPreviewMaterial => null;

	public static Material PaintPreview2Material => null;

	public static Material SceneAIGeneratingMaterial => null;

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
