using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class FollowInstantCommand : UMXCompositeCommand
	{
		private Vector3 followStartPoint;

		[field: SerializeField]
		public int[] PathVertexIDs { get; set; }

		[field: SerializeField]
		public int ProfileFaceID { get; set; }

		[field: SerializeField]
		public bool IsOpenPath { get; private set; }

		public FollowInstantCommand()
		{
		}

		public FollowInstantCommand(List<int> pathVertices, int profileFaceID, bool isOpenPath)
		{
		}

		protected override void ExecuteCommandsImpl()
		{
		}

		private List<Vector3> GetOptimalPath(out int nearestVertexIndex)
		{
			nearestVertexIndex = default(int);
			return null;
		}

		private void Calculate(List<Vector3> path, out List<PlaneEx> planes, out List<Vector3> directions)
		{
			planes = null;
			directions = null;
		}

		private void ModifyVertices(List<Vector3> sourcePosition, Vector3 planeNormal, Vector3 pathDirection)
		{
		}

		private List<List<int>> CreateNewVertices(List<Vector3> sourcePosition, List<PlaneEx> planes, List<Vector3> path, int idx)
		{
			return null;
		}

		private void CreateVerticesForward(List<List<int>> newFaces, List<Vector3> sourcePosition, List<PlaneEx> planes, List<Vector3> path, Vector3 pos, int currIndex)
		{
		}

		private void CreateVerticesBackward(List<List<int>> newFaces, List<Vector3> sourcePosition, List<PlaneEx> planes, List<Vector3> path, Vector3 pos, int currIndex)
		{
		}

		private void CreateNewFaces(List<List<int>> newVerticesGroup)
		{
		}
	}
}
