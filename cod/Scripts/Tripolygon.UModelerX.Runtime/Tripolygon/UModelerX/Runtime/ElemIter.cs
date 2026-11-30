using System;
using System.Collections;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class ElemIter : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		protected EdElemPool memPool;

		protected int currentID;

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

		public ElemIter(EdElemPool inMemPool)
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

		protected void StepToNextID()
		{
		}
	}
}
