using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVEdgeLoopSelectionCommand : UVEditorCompositeCommand, IUMXCommandUndoLabel
	{
		[SerializeField]
		public int UVChannel;

		[field: SerializeField]
		public int[] Loops { get; set; }

		[field: SerializeField]
		public SelectMode SelectMode { get; set; }

		string IUMXCommandUndoLabel.UndoRedoLabel
		{
			get
			{
				return null;
			}
		}

		protected override void ExecuteCommandsImpl()
		{
		}

		private void SelectDirection(int loopID, ref HashSet<int> loopHash)
		{
		}

		public UVEdgeLoopSelectionCommand()
		{
		}

		public UVEdgeLoopSelectionCommand(UModelerXEditableMesh modelerMesh, IEnumerable<int> inSelectedLoops = null, SelectMode inSelectMode = SelectMode.Plus)
		{
		}
	}
}
