using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVLSCMUnwrapCommand : UVPositionCommand
	{
		[SerializeField]
		private List<Vector2> uvs;

		[SerializeField]
		private List<int> loopIDs;

		private Dictionary<int, int> uvID2VertexIndex;

		private Dictionary<int, List<int>> vertexIndex2LoopIDs;

		private List<Vector3> vertices;

		private List<int> triangles;

		private List<int> uvIDs;

		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		public List<Vector2> UVs
		{
			get
			{
				return null;
			}
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		private UVLSCMUnwrapCommand()
		{
		}

		public UVLSCMUnwrapCommand(UModelerXEditableMesh modelerMesh, IEnumerable<int> inSelectedFaceIDs, int uvChannel)
		{
		}

		public override bool Verify()
		{
			return false;
		}

		private void Initailize()
		{
		}
	}
}
