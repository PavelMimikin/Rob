using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public abstract class ElemSelectionCommandCommon : UMXModelerCommandBase
	{
		[field: SerializeField]
		public int[] OriginalVertexIDs { get; private set; }

		[field: SerializeField]
		public int[] OriginalEdgeIDs { get; private set; }

		[field: SerializeField]
		public int[] OriginalFaceIDs { get; private set; }

		[field: SerializeField]
		public int[] OriginalLoopIDs { get; private set; }

		[field: SerializeField]
		public int[] OriginalUVIDs { get; private set; }

		[field: SerializeField]
		public bool IsSoftSelection { get; set; }

		[field: SerializeField]
		public AnimationCurve SoftSelectionCurve { get; set; }

		[field: SerializeField]
		public float SelectionRange { get; set; }

		[field: SerializeField]
		public int[] OriginalSoftVertexIDs { get; private set; }

		[field: SerializeField]
		public float[] OriginalSoftVertexWeights { get; private set; }

		public override UMXCommandModificationType ModificationType
		{
			get
			{
				return UMXCommandModificationType.None;
			}
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected void StoreOriginalElementIDs()
		{
		}

		protected void RevertSelection()
		{
		}

		protected void UpdateSelection()
		{
		}

		protected void UpdateSoftSelection()
		{
		}
	}
}
