using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class ElemUVSelectionCommand : ElemSelectionCommandCommon
	{
		[field: SerializeField]
		public int[] UVIDs { get; set; }

		[field: SerializeField]
		public int[] Loops { get; set; }

		[field: SerializeField]
		public SelectMode SelectMode { get; set; }

		[field: SerializeField]
		public int UVChannel { get; set; }

		private void Select()
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		private ElemUVSelectionCommand()
		{
		}

		public ElemUVSelectionCommand(UModelerXEditableMesh modelerMesh, IEnumerable<int> inSelectedUVs = null, IEnumerable<int> inSelectedLoops = null, IEnumerable<int> inSelectedFaces = null, SelectMode inSelectMode = SelectMode.Reset)
		{
		}
	}
}
