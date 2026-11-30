using System;
using System.Collections;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class LoopBackupIterFromVertex0ToVertex1OneAhead : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		private readonly int faceID;

		private readonly int startVertexID;

		private readonly int endVertexID;

		private readonly EdMeshPartialBackup edMesh;

		private int currentLoopID;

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

		public LoopBackupIterFromVertex0ToVertex1OneAhead(EdMeshPartialBackup inEdMesh, int inFaceID, int inVertexID0, int inVertexID1)
		{
		}

		protected int GetCurrentElem()
		{
			return 0;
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
