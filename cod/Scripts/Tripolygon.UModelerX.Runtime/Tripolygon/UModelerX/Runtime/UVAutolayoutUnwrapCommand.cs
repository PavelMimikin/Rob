using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVAutolayoutUnwrapCommand : UMXCompositeCommand
	{
		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		[field: SerializeField]
		public int[] HistoryFaceIDs { get; set; }

		[field: SerializeField]
		public int MaterialIndex { get; set; }

		[field: SerializeField]
		public int UVChannel { get; set; }

		[field: SerializeField]
		public int[] PlacedFaceIDs { get; set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		public UVAutolayoutUnwrapCommand()
		{
		}

		public UVAutolayoutUnwrapCommand(UModelerXEditableMesh inModelerMesh, List<int> inFaceIDs, List<int> inHistoryFaceIDs, int inMaterialIndex)
		{
		}
	}
}
