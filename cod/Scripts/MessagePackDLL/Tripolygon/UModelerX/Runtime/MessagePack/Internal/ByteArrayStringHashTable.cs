using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal
{
	public class ByteArrayStringHashTable : IEnumerable<KeyValuePair<string, int>>, IEnumerable
	{
		private struct Entry
		{
			public byte[] Key;

			public int Value;

			public override string ToString()
			{
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__10 : IEnumerator<KeyValuePair<string, int>>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private KeyValuePair<string, int> _003C_003E2__current;

			public ByteArrayStringHashTable _003C_003E4__this;

			private Entry[][] _003C_003E7__wrap1;

			private int _003C_003E7__wrap2;

			private Entry[] _003C_003E7__wrap3;

			private int _003C_003E7__wrap4;

			KeyValuePair<string, int> IEnumerator<KeyValuePair<string, int>>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(KeyValuePair<string, int>);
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
			public _003CGetEnumerator_003Ed__10(int _003C_003E1__state)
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

		private readonly Entry[][] buckets;

		private readonly ulong indexFor;

		public ByteArrayStringHashTable(int capacity)
		{
		}

		public ByteArrayStringHashTable(int capacity, float loadFactor)
		{
		}

		public void Add(string key, int value)
		{
		}

		public void Add(byte[] key, int value)
		{
		}

		private bool TryAddInternal(byte[] key, int value)
		{
			return false;
		}

		public bool TryGetValue(ArraySegment<byte> key, out int value)
		{
			value = default(int);
			return false;
		}

		private static ulong ByteArrayGetHashCode(byte[] x, int offset, int count)
		{
			return 0uL;
		}

		private static int CalculateCapacity(int collectionSize, float loadFactor)
		{
			return 0;
		}

		[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__10))]
		public IEnumerator<KeyValuePair<string, int>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
