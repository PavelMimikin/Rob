using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.Value.Stream;

namespace Framework.Value.Values
{
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 1 })]
	public class DictionaryValue : KeyValueCollectionValue<string>
	{
		[CompilerGenerated]
		private sealed class _003CAsMap_003Ed__2 : IEnumerable<KeyValuePair<IValue, IValue>>, IEnumerable, IEnumerator<KeyValuePair<IValue, IValue>>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			[Nullable(new byte[] { 0, 1, 1 })]
			private KeyValuePair<IValue, IValue> _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			[Nullable(0)]
			public DictionaryValue _003C_003E4__this;

			[Nullable(new byte[] { 0, 0, 1, 1 })]
			private IEnumerator<KeyValuePair<string, IValue>> _003C_003E7__wrap1;

			KeyValuePair<IValue, IValue> IEnumerator<KeyValuePair<IValue, IValue>>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(KeyValuePair<IValue, IValue>);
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
			public _003CAsMap_003Ed__2(int _003C_003E1__state)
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

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<KeyValuePair<IValue, IValue>> IEnumerable<KeyValuePair<IValue, IValue>>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		public override IValue this[string key]
		{
			get
			{
				return null;
			}
		}

		public override IValue this[IValue key]
		{
			get
			{
				return null;
			}
		}

		public override IEnumerable<string> Keys
		{
			get
			{
				return null;
			}
		}

		public DictionaryValue(IReadOnlyDictionary<string, IValue> items)
			: base((IReadOnlyDictionary<string, IValue>)null)
		{
		}

		public override IEnumerable<KeyValuePair<string, IValue>> AsDictionary()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CAsMap_003Ed__2))]
		public override IEnumerable<KeyValuePair<IValue, IValue>> AsMap()
		{
			return null;
		}

		public override IValue TryGetNode(string key)
		{
			return null;
		}

		public override IValue TryGetNode(IValue key)
		{
			return null;
		}

		public override bool TryGetValue(string key, out IValue value)
		{
			value = null;
			return false;
		}

		public override bool TryGetValue(IValue key, out IValue value)
		{
			value = null;
			return false;
		}

		public override bool Contains(string key)
		{
			return false;
		}

		public override bool Contains(IValue key)
		{
			return false;
		}

		public override void Write(IStream stream)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
