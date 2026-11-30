using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class DuplicateFacesCommand : UMXCompositeCommand
	{
		private Dictionary<int, int> duplicateVertexIDDictionary;

		private Dictionary<int, int> duplicateUVIDDictionary;

		[field: SerializeField]
		public bool SelectFaces { get; set; }

		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		[field: SerializeField]
		public List<int> DuplicatedFaceIDs { get; private set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		private int DuplicateVertex(int vertexID)
		{
			return 0;
		}

		private int DuplicateUV(int uvID)
		{
			return 0;
		}

		public DuplicateFacesCommand()
		{
		}

		public DuplicateFacesCommand(List<int> inFaceIDs, bool bInSelectFaces = true)
		{
		}
	}
}
