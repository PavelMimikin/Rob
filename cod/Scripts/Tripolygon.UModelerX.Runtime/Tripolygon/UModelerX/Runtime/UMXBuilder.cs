using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public abstract class UMXBuilder
	{
		public abstract EdBuildVersion RenderableMeshVersion { get; }

		public abstract void BuildVersionReset();

		public abstract void WritePickingMesh(EdMesh edMesh, Mesh mesh);

		public abstract void WriteRenderableMesh(EdMesh edMesh, RenderableMesh renderableMesh);

		public abstract void WriteRenderableMeshOptimizer(EdMesh edMesh, RenderableMesh renderableMesh);
	}
}
