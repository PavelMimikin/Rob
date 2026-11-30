using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Utils.MeshTransformationTool.Simplify
{
	internal struct DelayedSimplifyJobContainer
	{
		public TaskCompletionSource<MeshResult> TaskSource;

		public CancellationToken CancellationToken;

		public bool JobIsQueued;

		public float Quality;

		public Mesh OriginalMesh;

		public Mesh WorkMesh;

		public SimplificationOptions SimplificationOptions;

		public MeshDataArray SourceArray;

		public MeshDataArray DestinationArray;

		public void Clear()
		{
		}
	}
}
