using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class VertexIDRenderer : IDRenderer
	{
		private static VertexIDRenderer current;

		private Material editorMaterialVertexId;

		private Shader vertexIDShader;

		public static VertexIDRenderer Current
		{
			get
			{
				return null;
			}
		}

		protected override Shader IDShader
		{
			get
			{
				return null;
			}
		}

		protected override Material EditorMaterialId
		{
			get
			{
				return null;
			}
		}

		public int PickVertexID(Camera cameraSceneView, Vector2 pos, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect)
		{
			return 0;
		}

		public int[] PickVertexIDs(Camera cameraSceneView, Rect rect, IElemPickerMethods elemPickerMethods, bool backfaceSelect)
		{
			return null;
		}

		public int[] PickVertexIDs(Camera cameraSceneView, Vector2 pos, float radius, IElemPickerMethods elemPickerMethods, bool backfaceSelect)
		{
			return null;
		}

		public int[] PickVertexIDs(Camera cameraSceneView, Vector2Int pos0, Vector2Int pos1, int radius, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect)
		{
			return null;
		}
	}
}
