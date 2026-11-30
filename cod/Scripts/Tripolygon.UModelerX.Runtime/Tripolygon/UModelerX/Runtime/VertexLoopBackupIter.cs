using System;
using System.Collections;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class VertexLoopBackupIter : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		protected readonly EdMeshPartialBackup edMesh;

		protected readonly int vertexID;

		protected int loopID;

		protected int currentEdgeID;

		protected int currentLoopID;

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

		public VertexLoopBackupIter(EdMeshPartialBackup inEdMesh, int inVertexID)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		private bool EdgeNext()
		{
			return false;
		}

		private bool LoopNext()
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
