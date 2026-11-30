using System;
using System.Collections;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class DiskEdgeBackupIter : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		protected readonly EdMeshPartialBackup edMesh;

		protected readonly int vertexID;

		protected int currentEdgeID;

		public int Current
		{
			get
			{
				return 0;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				return null;
			}
		}

		public static void GetDiskEdges(EdMeshPartialBackup inEdMesh, int inVertexID, List<int> edgeIDs)
		{
		}

		public DiskEdgeBackupIter(EdMeshPartialBackup inEdMesh, int inVertexID)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public IEnumerator<int> GetEnumerator()
		{
			return null;
		}

		void IDisposable.Dispose()
		{
		}
	}
}
