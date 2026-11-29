using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class MirrorPickingMesh : IElemPickerMethods
{
	[SerializeField]
	private EdMesh mesh;

	private EditorMeshes editorMeshes;

	[SerializeField]
	private UModelerXEditableMesh modeler;

	private EdElemSelection edElemSelection;

	bool IElemPickerMethods.ApplyAnimation => false;

	public List<int> OnlyVertices => null;

	public List<int> OnlyEdges => null;

	public UModelerXEditableMesh GetModeler()
	{
		return null;
	}

	public Transform GetTM()
	{
		return null;
	}

	public EdMesh GetEdMesh()
	{
		return null;
	}

	public EditorMeshes GetEditorMeshes()
	{
		return null;
	}

	ComputeMesh IElemPickerMethods.GetComputePickingMesh()
	{
		return default;
	}

	public Mesh GetPickingMesh(EditorMeshes.EditorMeshIndex editorMeshIndex)
	{
		return null;
	}

	public EdBuildVersion GetBuildVersion()
	{
		return default;
	}

	public void SetModifier(UMXModifier modifier)
	{
	}

	public void SetEdMesh(UMXModifier modifier, EdMesh sourceMesh, EdElemSelection edElemSelection)
	{
	}

	public void Render(EdElemSelection edElemSelection)
	{
	}
}
