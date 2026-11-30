using System;
using System.Collections;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class FaceLoopBackupIter : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		protected readonly int faceID;

		protected readonly EdMeshPartialBackup edMesh;

		protected int currentLoopID;

		private readonly bool reverseBackupIter;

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

		public FaceLoopBackupIter(EdMeshPartialBackup inEdMesh, int inFaceID, bool inReverseBackupIter = false)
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
