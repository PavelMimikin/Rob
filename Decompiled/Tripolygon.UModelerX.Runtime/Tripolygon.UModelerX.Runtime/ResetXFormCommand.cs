using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class ResetXFormCommand : UMXModelerCommandBase
{
	public enum Type
	{
		All,
		Position,
		Rotate,
		Scale
	}

	[SerializeField]
	private Vector3 originalPos;

	[SerializeField]
	private Quaternion originalRot;

	[SerializeField]
	private Vector3 originalScale;

	[SerializeField]
	private Matrix4x4 resetTM;

	public override EdBuildHint BuildHint => EdBuildHint.None;

	[field: SerializeField]
	private Type ResetType { get; set; }

	[field: SerializeField]
	public bool ScaleFlip { get; set; }

	protected override void OnExecute(UMXCommandContext commandContext)
	{
	}

	protected override void OnUndo(UMXCommandContext commandContext)
	{
	}

	private void TransformEdMesh(Matrix4x4 tm)
	{
	}

	public ResetXFormCommand()
	{
	}

	public ResetXFormCommand(Type inResetType)
	{
	}
}
