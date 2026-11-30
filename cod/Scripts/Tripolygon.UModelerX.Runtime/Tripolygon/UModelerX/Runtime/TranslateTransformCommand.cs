using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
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

		public override UMXCommandModificationType ModificationType
		{
			get
			{
				return UMXCommandModificationType.None;
			}
		}

		[field: SerializeField]
		public Transform Transform { get; set; }

		[field: SerializeField]
		public Transform SymmetryTransform { get; set; }

		[field: SerializeField]
		public Vector3 Pos { get; set; }

		[field: SerializeField]
		public Quaternion Rot { get; set; }

		[field: SerializeField]
		public Vector3 Scale { get; set; }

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
}
