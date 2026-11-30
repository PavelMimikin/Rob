using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public interface IElemPickerMethods
	{
		bool ApplyAnimation { get; }

		List<int> OnlyVertices { get; }

		List<int> OnlyEdges { get; }

		Transform GetTM();

		EdMesh GetEdMesh();

		Mesh GetPickingMesh(EditorMeshes.EditorMeshIndex editorMeshIndex);

		ComputeMesh GetComputePickingMesh();

		EdBuildVersion GetBuildVersion();
	}
}
