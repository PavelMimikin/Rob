using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdgeIDRenderer : IDRenderer
	{
		private static EdgeIDRenderer current;

		private Material editorMaterialEdgeId;

		private Shader edgeIDShader;

		public static EdgeIDRenderer Current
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

		public int PickEdgeID(Camera cameraSceneView, Vector2 pos, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect)
		{
			return 0;
		}

		public int[] PickEdgeIDs(Camera cameraSceneView, Rect rect, IElemPickerMethods pickerMethods, bool backfaceSelect)
		{
			return null;
		}

		public int[] PickEdgeIDs(Camera cameraSceneView, Vector2 pos, float radius, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect)
		{
			return null;
		}

		public int[] PickEdgeIDs(Camera cameraSceneView, Vector2Int pos0, Vector2Int pos1, int radius, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect)
		{
			return null;
		}
	}
}
