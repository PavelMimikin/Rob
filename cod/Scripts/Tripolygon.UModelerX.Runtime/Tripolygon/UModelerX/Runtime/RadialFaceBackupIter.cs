using System;
using System.Collections;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class RadialFaceBackupIter : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		protected readonly EdMeshPartialBackup edMesh;

		protected readonly int edgeID;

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

		public static void GetRadialFaces(EdMeshPartialBackup edMesh, int edgeID, List<int> edgeRadialFaces)
		{
		}

		public RadialFaceBackupIter(EdMeshPartialBackup inEdMesh, int inEdgeID)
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
