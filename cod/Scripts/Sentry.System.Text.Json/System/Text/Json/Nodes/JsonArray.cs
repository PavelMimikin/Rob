using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Nodes
{
	[NullableContext(2)]
	[Nullable(0)]
	[DebuggerDisplay("JsonArray[{List.Count}]")]
	[DebuggerTypeProxy(typeof(DebugView))]
	internal sealed class JsonArray : JsonNode, IList<JsonNode>, ICollection<JsonNode>, IEnumerable<JsonNode>, IEnumerable
	{
		[ExcludeFromCodeCoverage]
		private sealed class DebugView
		{
			[DebuggerDisplay("{Display,nq}")]
			private struct DebugViewItem
			{
				[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
				public JsonNode Value;

				[DebuggerBrowsable(DebuggerBrowsableState.Never)]
				public string Display
				{
					get
					{
						return null;
					}
				}
			}

			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly JsonArray _node;

			public string Json
			{
				get
				{
					return null;
				}
			}

			public string Path
			{
				get
				{
					return null;
				}
			}

			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			private DebugViewItem[] Items
			{
				get
				{
					return null;
				}
			}

			public DebugView(JsonArray node)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CGetValues_003Ed__9<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private T _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public JsonArray _003C_003E4__this;

			private List<JsonNode>.Enumerator _003C_003E7__wrap1;

			T IEnumerator<T>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(T);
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
			public _003CGetValues_003Ed__9(int _003C_003E1__state)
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
			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private JsonElement? _jsonElement;

		private List<JsonNode> _list;

		[Nullable(new byte[] { 1, 2 })]
		internal List<JsonNode> List
		{
			get
			{
				return null;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		bool ICollection<JsonNode>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		public JsonArray(JsonNodeOptions? options = null)
		{
		}

		public JsonArray(JsonNodeOptions options, [Nullable(new byte[] { 1, 2 })] params JsonNode[] items)
		{
		}

		public JsonArray([Nullable(new byte[] { 1, 2 })] params JsonNode[] items)
		{
		}

		internal override JsonValueKind GetValueKindCore()
		{
			return JsonValueKind.Undefined;
		}

		internal override JsonNode DeepCloneCore()
		{
			return null;
		}

		internal override bool DeepEqualsCore(JsonNode node)
		{
			return false;
		}

		internal int GetElementIndex(JsonNode node)
		{
			return 0;
		}

		[NullableContext(1)]
		[IteratorStateMachine(typeof(_003CGetValues_003Ed__9<>))]
		public IEnumerable<T> GetValues<T>()
		{
			return null;
		}

		private void InitializeFromArray(JsonNode[] items)
		{
		}

		public static JsonArray Create(JsonElement element, JsonNodeOptions? options = null)
		{
			return null;
		}

		internal JsonArray(JsonElement element, JsonNodeOptions? options = null)
		{
		}

		[RequiresUnreferencedCode("Creating JsonValue instances with non-primitive types is not compatible with trimming. It can result in non-primitive types being serialized, which may have their members trimmed.")]
		[RequiresDynamicCode("Creating JsonValue instances with non-primitive types requires generating code at runtime.")]
		public void Add<T>(T value)
		{
		}

		internal JsonNode GetItem(int index)
		{
			return null;
		}

		internal void SetItem(int index, JsonNode value)
		{
		}

		internal override void GetPath(List<string> path, JsonNode child)
		{
		}

		[NullableContext(1)]
		public override void WriteTo(Utf8JsonWriter writer, [Nullable(2)] JsonSerializerOptions options = null)
		{
		}

		private List<JsonNode> InitializeList()
		{
			return null;
		}

		private void GetUnderlyingRepresentation(out List<JsonNode> list, out JsonElement? jsonElement)
		{
			list = null;
			jsonElement = null;
		}

		public void Add(JsonNode item)
		{
		}

		public void Clear()
		{
		}

		public bool Contains(JsonNode item)
		{
			return false;
		}

		public int IndexOf(JsonNode item)
		{
			return 0;
		}

		public void Insert(int index, JsonNode item)
		{
		}

		public bool Remove(JsonNode item)
		{
			return false;
		}

		public void RemoveAt(int index)
		{
		}

		void ICollection<JsonNode>.CopyTo(JsonNode[] array, int index)
		{
		}

		public IEnumerator<JsonNode> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		private static void DetachParent(JsonNode item)
		{
		}
	}
}
