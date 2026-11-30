using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class FaceIDRenderer : IDRenderer
	{
		private static FaceIDRenderer current;

		private Material editorMaterialFaceId;

		private Shader faceIDShader;

		public static FaceIDRenderer Current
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

		public int PickFaceID(Camera cameraSceneView, Vector2 pos, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect)
		{
			return 0;
		}

		public int[] PickFaceIDs(Camera cameraSceneView, Rect rect, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect)
		{
			return null;
		}

		public int[] PickFaceIDs(Camera cameraSceneView, Vector2 pos, float radius, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect)
		{
			return null;
		}

		public int[] PickFaceIDs(Camera cameraSceneView, Vector2Int pos0, Vector2Int pos1, int radius, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect)
		{
			return null;
		}
	}
}
