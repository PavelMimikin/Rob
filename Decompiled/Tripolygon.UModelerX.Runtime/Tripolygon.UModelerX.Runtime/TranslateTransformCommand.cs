using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class TranslateTransformCommand : UMXModelerCommandBase
{
	[SerializeField]
	private bool backup;

	[SerializeField]
	private Vector3 worldPosition;

	[SerializeField]
	private Quaternion localRotation;

	[SerializeField]
	private Quaternion worldRotation;

	[SerializeField]
	private Vector3 symmetricWorldPosition;

	[SerializeField]
	private Quaternion symmetricLocalRotation;

	[SerializeField]
	private Quaternion symmetricWorldRotation;

	[SerializeField]
	private Vector3 localScale;

	[SerializeField]
	private Vector3 lossyScale;

	[SerializeField]
	private Matrix4x4 modelerLocalToWorld;

	public override UMXCommandModificationType ModificationType => UMXCommandModificationType.None;

	[field: SerializeField]
	public Transform Transform { get; set; }

	[field: SerializeField]
	public Transform SymmetryTransform { get; set; }

	[field: SerializeField]
	public Vector3 Pos
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public Quaternion Rot
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public Vector3 Scale
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	protected override void OnExecute(UMXCommandContext commandContext)
	{
	}

	internal void UpdateTranslate()
	{
	}

	protected override void OnUndo(UMXCommandContext commandContext)
	{
	}

	public TranslateTransformCommand()
	{
	}

	public TranslateTransformCommand(Transform inTransform, Transform inSymmetryTransform)
	{
	}

	public void TranslateDelta(Vector3 pos, Quaternion rot, Vector3 scale)
	{
	}

	public void Translate(Vector3 pos, Quaternion rot)
	{
	}
}
