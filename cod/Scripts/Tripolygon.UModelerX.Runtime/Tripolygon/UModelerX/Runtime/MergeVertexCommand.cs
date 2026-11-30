using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class MergeVertexCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
	{
		public HashSet<int> KillOnlyEdgesAnotherVertexIDs;

		public HashSet<int> KillEdges;

		public HashSet<int> KillUVs;

		[TupleElementNames(new string[] { "faceID", "channel" })]
		private Dictionary<ValueTuple<int, int>, int> FaceChannelToNewUVID;

		[TupleElementNames(new string[] { "faceID", "channel" })]
		private Dictionary<ValueTuple<int, int>, int> FaceChannelToKeepUVID;

		[TupleElementNames(new string[] { "faceID", "channel" })]
		private Dictionary<ValueTuple<int, int>, HashSet<int>> FaceChannelToUVIDGroup;

		[TupleElementNames(new string[] { "vertices", "loopIDs", "channelUVIDs", "uvChannel", "uvIDs" })]
		[field: TupleElementNames(new string[] { "vertices", "loopIDs", "channelUVIDs", "uvChannel", "uvIDs" })]
		public Dictionary<int, ValueTuple<List<int>, List<int>, List<ValueTuple<int, List<int>>>>> FaceLoopVertexUVIDs
		{
			get; [param: TupleElementNames(new string[] { "vertices", "loopIDs", "channelUVIDs", "uvChannel", "uvIDs" })]
			set;
		}

		[field: SerializeField]
		public List<int> VertexIDList { get; set; }

		[field: SerializeField]
		public Vector3 TargetPosition { get; set; }

		public Dictionary<HashSet<int>, Vector2> NewUVs { get; set; }

		[field: SerializeField]
		public int CreatedVertexID { get; private set; }

		void IEdMeshShelfExecutor.InitailizeShelf()
		{
		}

		void IEdMeshShelfExecutor.KillElement()
		{
		}

		void IEdMeshShelfExecutor.CreateElement()
		{
		}

		void IEdMeshShelfExecutor.ModifyElement()
		{
		}

		private void InitailizeShelf()
		{
		}

		private void KillElement()
		{
		}

		private void CreateElement()
		{
		}

		private bool AreLoopsConsecutive(List<int> killLoopIDs, List<int> allLoopIDs)
		{
			return false;
		}

		private List<ValueTuple<int, int>> GetKillLoopGroups(List<int> killLoopIDs, List<int> allLoopIDs)
		{
			return null;
		}

		private int GetNextLoopID(int loopID)
		{
			return 0;
		}

		public MergeVertexCommand()
		{
		}

		public MergeVertexCommand(List<int> inVertexIDList, Vector3 inPosition)
		{
		}
	}
}
