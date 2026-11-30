using System;
using System.Collections;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class FaceLoopIter : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		protected readonly EdMesh edMesh;

		protected int currentLoopID;

		private FaceToLoopWalker walker;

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

		public FaceLoopIter(EdMesh inEdMesh, int inFaceID)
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
