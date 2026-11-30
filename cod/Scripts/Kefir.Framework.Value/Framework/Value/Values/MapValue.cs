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
	public class MapValue : KeyValueCollectionValue<IValue>
	{
		[CompilerGenerated]
		private sealed class _003CAsDictionary_003Ed__1 : IEnumerable<KeyValuePair<string, IValue>>, IEnumerable, IEnumerator<KeyValuePair<string, IValue>>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			[Nullable(new byte[] { 0, 1, 1 })]
			private KeyValuePair<string, IValue> _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			[Nullable(0)]
			public MapValue _003C_003E4__this;

			[Nullable(new byte[] { 0, 0, 1, 1 })]
			private IEnumerator<KeyValuePair<IValue, IValue>> _003C_003E7__wrap1;

			KeyValuePair<string, IValue> IEnumerator<KeyValuePair<string, IValue>>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(KeyValuePair<string, IValue>);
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
			public _003CAsDictionary_003Ed__1(int _003C_003E1__state)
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
			IEnumerator<KeyValuePair<string, IValue>> IEnumerable<KeyValuePair<string, IValue>>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class _003Cget_Keys_003Ed__14 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private string _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			[Nullable(0)]
			public MapValue _003C_003E4__this;

			[Nullable(new byte[] { 0, 1 })]
			private IEnumerator<IValue> _003C_003E7__wrap1;

			string IEnumerator<string>.Current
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
			public _003Cget_Keys_003Ed__14(int _003C_003E1__state)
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
			IEnumerator<string> IEnumerable<string>.GetEnumerator()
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
			[IteratorStateMachine(typeof(_003Cget_Keys_003Ed__14))]
			get
			{
				return null;
			}
		}

		public MapValue(IReadOnlyDictionary<IValue, IValue> items)
			: base((IReadOnlyDictionary<IValue, IValue>)null)
		{
		}

		[IteratorStateMachine(typeof(_003CAsDictionary_003Ed__1))]
		public override IEnumerable<KeyValuePair<string, IValue>> AsDictionary()
		{
			return null;
		}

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
