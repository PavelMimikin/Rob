using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Linq.JsonPath
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ScanMultipleFilter : PathFilter
	{
		[CompilerGenerated]
		private sealed class _003CExecuteFilter_003Ed__2 : IEnumerable<JToken>, IEnumerable, IEnumerator<JToken>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private JToken _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			[Nullable(new byte[] { 0, 1 })]
			private IEnumerable<JToken> current;

			[Nullable(new byte[] { 0, 1 })]
			public IEnumerable<JToken> _003C_003E3__current;

			[Nullable(0)]
			public ScanMultipleFilter _003C_003E4__this;

			[Nullable(new byte[] { 0, 1 })]
			private IEnumerator<JToken> _003C_003E7__wrap1;

			[Nullable(0)]
			private JToken _003Cc_003E5__3;

			[Nullable(0)]
			private JToken _003Cvalue_003E5__4;

			[Nullable(0)]
			private JProperty _003Cproperty_003E5__5;

			[Nullable(new byte[] { 0, 1 })]
			private List<string>.Enumerator _003C_003E7__wrap5;

			JToken IEnumerator<JToken>.Current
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
			public _003CExecuteFilter_003Ed__2(int _003C_003E1__state)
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

			private void _003C_003Em__Finally2()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<JToken> IEnumerable<JToken>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private List<string> _names;

		public ScanMultipleFilter(List<string> names)
		{
		}

		[IteratorStateMachine(typeof(_003CExecuteFilter_003Ed__2))]
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, [Nullable(2)] JsonSelectSettings settings)
		{
			return null;
		}
	}
}
