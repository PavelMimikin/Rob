using System;
using System.Collections;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public abstract class FaceAndHoleElemIter : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		private FaceAndHoleToLoopWalker walker;

		protected readonly EdMesh edMesh;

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

		public FaceAndHoleElemIter(EdMesh inEdMesh, int inFaceID)
		{
		}

		protected abstract int GetCurrentElem();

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
