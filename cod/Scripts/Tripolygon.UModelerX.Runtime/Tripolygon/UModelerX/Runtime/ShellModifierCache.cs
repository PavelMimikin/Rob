namespace Tripolygon.UModelerX.Runtime
{
	public class ShellModifierCache
	{
		public float outerAmount;

		public float innerAmount;

		public int segments;

		public bool evenThickness;

		public int borderCount;

		public EdMesh edMesh;

		internal ShellVertex[] shellVertices;

		public EditorMeshes editorMeshes;

		~ShellModifierCache()
		{
		}

		public void Destroy()
		{
		}

		public void Build(EdMesh shellMesh)
		{
		}
	}
}
