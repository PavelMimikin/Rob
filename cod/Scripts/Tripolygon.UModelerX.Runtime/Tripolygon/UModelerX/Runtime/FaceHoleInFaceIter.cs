using System;
using System.Collections;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class FaceHoleInFaceIter : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		protected EdMesh edMesh;

		protected int faceID;

		protected int currentHoleID;

		private FaceToFaceHoleWalker walker;

		object IEnumerator.Current
		{
			get
			{
				return null;
			}
		}

		public int Current
		{
			get
			{
				return 0;
			}
		}

		public FaceHoleInFaceIter(EdMesh inEdMesh, int inFaceID)
		{
		}

		public virtual bool MoveNext()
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
