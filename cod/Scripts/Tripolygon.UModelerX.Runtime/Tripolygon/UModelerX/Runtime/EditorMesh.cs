using UnityEngine;
using UnityEngine.Rendering;

namespace Tripolygon.UModelerX.Runtime
{
	public class EditorMesh
	{
		public EdBuildVersion edBuildVersion;

		public Mesh editorMesh;

		public int SelectionVersion;

		public int SelectionUVChannel;

		public int HighlightID;

		public int EditorMeshCheckSelectedMaterial;

		public int EditorMeshCheckUVChannelFilter;

		public void DrawMesh(Matrix4x4 transformMatrix, Material material, CompareFunction depthTest = (CompareFunction)4, CullMode cullMode = (CullMode)2)
		{
		}

		internal void ResetVersion(EdBuildHint edBuildHint)
		{
		}

		internal void ResetSelectVersion()
		{
		}
	}
}
