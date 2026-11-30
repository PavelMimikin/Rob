using System;
using System.Collections;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class FaceHoleInFaceBackupIter : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		protected EdMeshPartialBackup edMesh;

		protected int faceID;

		protected int currentHoleID;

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

		public FaceHoleInFaceBackupIter(EdMeshPartialBackup inEdMesh, int inFaceID)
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
