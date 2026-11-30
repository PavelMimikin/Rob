using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace UnityMeshSimplifier
{
	public static class LODGenerator
	{
		private struct RendererInfo
		{
			public string name;

			public bool isStatic;

			public bool isNewMesh;

			public Transform transform;

			public Mesh mesh;

			public Material[] materials;

			public Transform rootBone;

			public Transform[] bones;
		}

		public static readonly string LODParentGameObjectName;

		public static readonly string LODAssetDefaultParentPath;

		public static readonly string AssetsRootPath;

		public static readonly string LODAssetUserData;

		public static LODGroup GenerateLODs(LODGeneratorHelper generatorHelper)
		{
			return null;
		}

		public static LODGroup GenerateLODs(GameObject gameObject, LODLevel[] levels, bool autoCollectRenderers, SimplificationOptions simplificationOptions)
		{
			return null;
		}

		public static LODGroup GenerateLODs(GameObject gameObject, LODLevel[] levels, bool autoCollectRenderers, SimplificationOptions simplificationOptions, string saveAssetsPath)
		{
			return null;
		}

		public static bool DestroyLODs(LODGeneratorHelper generatorHelper)
		{
			return false;
		}

		public static bool DestroyLODs(GameObject gameObject)
		{
			return false;
		}

		private static RendererInfo[] GetStaticRenderers(MeshRenderer[] renderers)
		{
			return null;
		}

		private static RendererInfo[] GetSkinnedRenderers(SkinnedMeshRenderer[] renderers)
		{
			return null;
		}

		private static RendererInfo[] CombineStaticMeshes(Transform transform, int levelIndex, MeshRenderer[] renderers)
		{
			return null;
		}

		private static RendererInfo[] CombineSkinnedMeshes(Transform transform, int levelIndex, SkinnedMeshRenderer[] renderers)
		{
			return null;
		}

		private static void ParentAndResetTransform(Transform transform, Transform parentTransform)
		{
		}

		private static void ParentAndOffsetTransform(Transform transform, Transform parentTransform, Transform originalTransform)
		{
		}

		private static Renderer CreateLevelRenderer(GameObject gameObject, int levelIndex, [In][IsReadOnly] ref LODLevel level, Transform levelTransform, int rendererIndex, [In][IsReadOnly] ref RendererInfo renderer, [In][IsReadOnly] ref SimplificationOptions simplificationOptions, string saveAssetsPath)
		{
			return null;
		}

		private static MeshRenderer CreateStaticLevelRenderer(string name, Transform parentTransform, Transform originalTransform, Mesh mesh, Material[] materials, [In][IsReadOnly] ref LODLevel level)
		{
			return null;
		}

		private static SkinnedMeshRenderer CreateSkinnedLevelRenderer(string name, Transform parentTransform, Transform originalTransform, Mesh mesh, Material[] materials, Transform rootBone, Transform[] bones, [In][IsReadOnly] ref LODLevel level)
		{
			return null;
		}

		private static Transform FindBestRootBone(Transform transform, SkinnedMeshRenderer[] skinnedMeshRenderers)
		{
			return null;
		}

		private static void SetupLevelRenderer(Renderer renderer, [In][IsReadOnly] ref LODLevel level)
		{
		}

		private static Renderer[] GetChildRenderersForLOD(GameObject gameObject)
		{
			return null;
		}

		private static void CollectChildRenderersForLOD(Transform transform, List<Renderer> resultRenderers)
		{
		}

		private static Mesh SimplifyMesh(Mesh mesh, float quality, [In][IsReadOnly] ref SimplificationOptions options)
		{
			return null;
		}

		private static void DestroyObject(Object obj)
		{
		}

		private static void CreateBackup(GameObject gameObject, Renderer[] originalRenderers)
		{
		}

		private static void RestoreBackup(GameObject gameObject)
		{
		}

		private static string ValidateSaveAssetsPath(string saveAssetsPath)
		{
			return null;
		}
	}
}
