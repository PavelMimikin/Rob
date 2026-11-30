using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Utils.MeshTransformationTool
{
	internal struct DelayedCutoutJobContainer
	{
		public TaskCompletionSource<MeshResult> TaskSource;

		public CancellationToken CancellationToken;

		public bool JobIsQueued;

		public Mesh OriginalMesh;

		public Obb[] Obbs;

		public MeshDataArray SourceArray;

		public MeshDataArray DestinationArray;

		public Mesh WorkMesh;

		public void Clear()
		{
		}
	}
}
