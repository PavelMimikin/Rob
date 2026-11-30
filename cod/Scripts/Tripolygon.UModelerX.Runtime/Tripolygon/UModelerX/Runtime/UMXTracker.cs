using System;
using System.Collections;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public abstract class UMXTracker : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		protected readonly EdMesh edMesh;

		protected readonly int initElemID;

		protected HashSet<int> loopCheck;

		public int Current { get; protected set; }

		protected virtual int LoopCheckCurrent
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

		protected UMXTracker(EdMesh inEdMesh, int inInitElemID)
		{
		}

		protected abstract bool StepNext();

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
