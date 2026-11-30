using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class UModelerXHotspotMesh
	{
		[SerializeField]
		private EdMesh edMesh;

		private EditorMeshes editorMeshes;

		public EditorMeshes EditorMeshes
		{
			get
			{
				return null;
			}
		}

		public void InitOverlay()
		{
		}

		public void Render(Matrix4x4 tm, Rect viewPort, EdElemSelection edElemSelection)
		{
		}

		public void Build(UModelerXHotspot hotspotLayout)
		{
		}

		public void UpdateSelection()
		{
		}
	}
}
