using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Models.HitBox.Data;

namespace Models.HitBox.HitBoxesDataCollection
{
	public class HitBoxesDataCollection : IHitBoxesDataCollection, IEnumerable<HitBoxesData>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__5 : IEnumerator<HitBoxesData>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private HitBoxesData _003C_003E2__current;

			public HitBoxesDataCollection _003C_003E4__this;

			private int _003Ci_003E5__2;

			HitBoxesData IEnumerator<HitBoxesData>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGetEnumerator_003Ed__5(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private readonly int _capacity;

		private readonly HitBoxesData[] _array;

		public HitBoxesDataCollection(int capacity, Func<HitBoxesData> build)
		{
		}

		public HitBoxesData Get(long tickIndex)
		{
			return null;
		}

		private int GetIndex(long value)
		{
			return 0;
		}

		[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__5))]
		public IEnumerator<HitBoxesData> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
