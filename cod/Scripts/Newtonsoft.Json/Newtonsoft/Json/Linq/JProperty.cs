using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Newtonsoft.Json.Linq
{
	[NullableContext(1)]
	[Nullable(0)]
	public class JProperty : JContainer
	{
		[Nullable(0)]
		private class JPropertyList : IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable
		{
			[CompilerGenerated]
			private sealed class _003CGetEnumerator_003Ed__1 : IEnumerator<JToken>, IEnumerator, IDisposable
			{
				private int _003C_003E1__state;

				private JToken _003C_003E2__current;

				[Nullable(0)]
				public JPropertyList _003C_003E4__this;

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
				public _003CGetEnumerator_003Ed__1(int _003C_003E1__state)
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

			[Nullable(2)]
			internal JToken _token;

			public int Count
			{
				get
				{
					return 0;
				}
			}

			public bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			public JToken this[int index]
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__1))]
			public IEnumerator<JToken> GetEnumerator()
			{
				return null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			public void Add(JToken item)
			{
			}

			public void Clear()
			{
			}

			public bool Contains(JToken item)
			{
				return false;
			}

			public void CopyTo(JToken[] array, int arrayIndex)
			{
			}

			public bool Remove(JToken item)
			{
				return false;
			}

			public int IndexOf(JToken item)
			{
				return 0;
			}

			public void Insert(int index, JToken item)
			{
			}

			public void RemoveAt(int index)
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<JProperty> _003C_003Et__builder;

			[Nullable(0)]
			public JsonReader reader;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			public JsonLoadSettings settings;

			[Nullable(0)]
			private JProperty _003Cp_003E5__2;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CWriteToAsync_003Ed__1 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public Task task;

			[Nullable(0)]
			public JProperty _003C_003E4__this;

			[Nullable(0)]
			public JsonWriter writer;

			public CancellationToken cancellationToken;

			[Nullable(new byte[] { 0, 1 })]
			public JsonConverter[] converters;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly JPropertyList _content;

		private readonly string _name;

		protected override IList<JToken> ChildrenTokens
		{
			get
			{
				return null;
			}
		}

		public string Name
		{
			[DebuggerStepThrough]
			get
			{
				return null;
			}
		}

		public new JToken Value
		{
			[DebuggerStepThrough]
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override JTokenType Type
		{
			[DebuggerStepThrough]
			get
			{
				return JTokenType.None;
			}
		}

		public override Task WriteToAsync(JsonWriter writer, CancellationToken cancellationToken, params JsonConverter[] converters)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CWriteToAsync_003Ed__1))]
		private Task WriteToAsync(Task task, JsonWriter writer, CancellationToken cancellationToken, params JsonConverter[] converters)
		{
			return null;
		}

		private Task WriteValueAsync(JsonWriter writer, CancellationToken cancellationToken, JsonConverter[] converters)
		{
			return null;
		}

		public new static Task<JProperty> LoadAsync(JsonReader reader, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CLoadAsync_003Ed__4))]
		public new static Task<JProperty> LoadAsync(JsonReader reader, [Nullable(2)] JsonLoadSettings settings, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public JProperty(JProperty other)
		{
		}

		internal JProperty(JProperty other, [Nullable(2)] JsonCloneSettings settings)
		{
		}

		internal override JToken GetItem(int index)
		{
			return null;
		}

		[NullableContext(2)]
		internal override void SetItem(int index, JToken item)
		{
		}

		[NullableContext(2)]
		internal override bool RemoveItem(JToken item)
		{
			return false;
		}

		internal override void RemoveItemAt(int index)
		{
		}

		[NullableContext(2)]
		internal override int IndexOfItem(JToken item)
		{
			return 0;
		}

		[NullableContext(2)]
		internal override bool InsertItem(int index, JToken item, bool skipParentCheck, bool copyAnnotations)
		{
			return false;
		}

		[NullableContext(2)]
		internal override bool ContainsItem(JToken item)
		{
			return false;
		}

		internal override void MergeItem(object content, [Nullable(2)] JsonMergeSettings settings)
		{
		}

		internal override void ClearItems()
		{
		}

		internal override bool DeepEquals(JToken node)
		{
			return false;
		}

		internal override JToken CloneToken([Nullable(2)] JsonCloneSettings settings)
		{
			return null;
		}

		internal JProperty(string name)
		{
		}

		public JProperty(string name, params object[] content)
		{
		}

		public JProperty(string name, [Nullable(2)] object content)
		{
		}

		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
		}

		internal override int GetDeepHashCode()
		{
			return 0;
		}

		public new static JProperty Load(JsonReader reader)
		{
			return null;
		}

		public new static JProperty Load(JsonReader reader, [Nullable(2)] JsonLoadSettings settings)
		{
			return null;
		}
	}
}
