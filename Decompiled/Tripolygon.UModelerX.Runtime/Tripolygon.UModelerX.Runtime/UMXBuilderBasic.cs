using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

public class UMXBuilderBasic : UMXBuilder
{
	private BuildRendererableMeshCache rendererableMeshCache;

	public override EdBuildVersion RenderableMeshVersion => default;

	public override void BuildVersionReset()
	{
	}

	public override void WriteRenderableMesh(EdMesh edMesh, RenderableMesh renderableMesh)
	{
	}

	public override void WritePickingMesh(EdMesh edMesh, Mesh mesh)
	{
	}

	public override void WriteRenderableMeshOptimizer(EdMesh edMesh, RenderableMesh renderableMesh)
	{
	}
}
