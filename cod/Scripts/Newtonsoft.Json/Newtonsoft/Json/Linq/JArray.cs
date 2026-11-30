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
	public class JArray : JContainer, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadAsync_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<JArray> _003C_003Et__builder;

			[Nullable(0)]
			public JsonReader reader;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			public JsonLoadSettings settings;

			[Nullable(0)]
			private JArray _003Ca_003E5__2;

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
		private struct _003CWriteToAsync_003Ed__0 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public JsonWriter writer;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			public JArray _003C_003E4__this;

			[Nullable(new byte[] { 0, 1 })]
			public JsonConverter[] converters;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			private int _003Ci_003E5__2;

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

		private readonly List<JToken> _values;

		protected override IList<JToken> ChildrenTokens
		{
			get
			{
				return null;
			}
		}

		public override JTokenType Type
		{
			get
			{
				return JTokenType.None;
			}
		}

		[Nullable(2)]
		public override JToken this[object key]
		{
			get
			{
				return null;
			}
			[param: Nullable(2)]
			set
			{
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

		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		[AsyncStateMachine(typeof(_003CWriteToAsync_003Ed__0))]
		public override Task WriteToAsync(JsonWriter writer, CancellationToken cancellationToken, params JsonConverter[] converters)
		{
			return null;
		}

		public new static Task<JArray> LoadAsync(JsonReader reader, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CLoadAsync_003Ed__2))]
		public new static Task<JArray> LoadAsync(JsonReader reader, [Nullable(2)] JsonLoadSettings settings, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public JArray()
		{
		}

		public JArray(JArray other)
		{
		}

		internal JArray(JArray other, [Nullable(2)] JsonCloneSettings settings)
		{
		}

		public JArray(params object[] content)
		{
		}

		public JArray(object content)
		{
		}

		internal override bool DeepEquals(JToken node)
		{
			return false;
		}

		internal override JToken CloneToken([Nullable(2)] JsonCloneSettings settings = null)
		{
			return null;
		}

		public new static JArray Load(JsonReader reader)
		{
			return null;
		}

		public new static JArray Load(JsonReader reader, [Nullable(2)] JsonLoadSettings settings)
		{
			return null;
		}

		public new static JArray Parse(string json)
		{
			return null;
		}

		public new static JArray Parse(string json, [Nullable(2)] JsonLoadSettings settings)
		{
			return null;
		}

		public new static JArray FromObject(object o)
		{
			return null;
		}

		public new static JArray FromObject(object o, JsonSerializer jsonSerializer)
		{
			return null;
		}

		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
		}

		[NullableContext(2)]
		internal override int IndexOfItem(JToken item)
		{
			return 0;
		}

		internal override void MergeItem(object content, [Nullable(2)] JsonMergeSettings settings)
		{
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

		public IEnumerator<JToken> GetEnumerator()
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

		internal override int GetDeepHashCode()
		{
			return 0;
		}
	}
}
