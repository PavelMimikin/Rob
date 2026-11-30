using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Linq.JsonPath
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class FieldMultipleFilter : PathFilter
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
			public FieldMultipleFilter _003C_003E4__this;

			[Nullable(0)]
			private JsonSelectSettings settings;

			[Nullable(0)]
			public JsonSelectSettings _003C_003E3__settings;

			[Nullable(new byte[] { 0, 1 })]
			private IEnumerator<JToken> _003C_003E7__wrap1;

			[Nullable(0)]
			private JObject _003Co_003E5__3;

			[Nullable(new byte[] { 0, 1 })]
			private List<string>.Enumerator _003C_003E7__wrap3;

			[Nullable(0)]
			private string _003Cname_003E5__5;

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

		internal List<string> Names;

		public FieldMultipleFilter(List<string> names)
		{
		}

		[IteratorStateMachine(typeof(_003CExecuteFilter_003Ed__2))]
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, [Nullable(2)] JsonSelectSettings settings)
		{
			return null;
		}
	}
}
