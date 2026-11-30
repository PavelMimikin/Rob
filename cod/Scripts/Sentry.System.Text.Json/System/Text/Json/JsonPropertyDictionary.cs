using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Json
{
	internal sealed class JsonPropertyDictionary<T> where T : class
	{
		private sealed class KeyCollection : IList<string>, ICollection<string>, IEnumerable<string>, IEnumerable
		{
			[CompilerGenerated]
			private sealed class _003CGetEnumerator_003Ed__14 : IEnumerator<string>, IEnumerator, IDisposable
			{
				private int _003C_003E1__state;

				private string _003C_003E2__current;

				public KeyCollection _003C_003E4__this;

				private List<KeyValuePair<string, T>>.Enumerator _003C_003E7__wrap1;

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
				public _003CGetEnumerator_003Ed__14(int _003C_003E1__state)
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
			}

			[CompilerGenerated]
			private sealed class _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
			{
				private int _003C_003E1__state;

				private object _003C_003E2__current;

				public KeyCollection _003C_003E4__this;

				private List<KeyValuePair<string, T>>.Enumerator _003C_003E7__wrap1;

				object IEnumerator<object>.Current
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
				public _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__9(int _003C_003E1__state)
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
			}

			private readonly JsonPropertyDictionary<T> _parent;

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

			public string this[int index]
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			public KeyCollection(JsonPropertyDictionary<T> jsonObject)
			{
			}

			[IteratorStateMachine(typeof(JsonPropertyDictionary<>.KeyCollection._003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__9))]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			public void Add(string propertyName)
			{
			}

			public void Clear()
			{
			}

			public bool Contains(string propertyName)
			{
				return false;
			}

			public void CopyTo(string[] propertyNameArray, int index)
			{
			}

			[IteratorStateMachine(typeof(JsonPropertyDictionary<>.KeyCollection._003CGetEnumerator_003Ed__14))]
			public IEnumerator<string> GetEnumerator()
			{
				return null;
			}

			bool ICollection<string>.Remove(string propertyName)
			{
				return false;
			}

			public int IndexOf(string item)
			{
				return 0;
			}

			public void Insert(int index, string item)
			{
			}

			public void RemoveAt(int index)
			{
			}
		}

		private sealed class ValueCollection : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
		{
			[CompilerGenerated]
			private sealed class _003CGetEnumerator_003Ed__14 : IEnumerator<T>, IEnumerator, IDisposable
			{
				private int _003C_003E1__state;

				private T _003C_003E2__current;

				public ValueCollection _003C_003E4__this;

				private List<KeyValuePair<string, T>>.Enumerator _003C_003E7__wrap1;

				T IEnumerator<T>.Current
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
				public _003CGetEnumerator_003Ed__14(int _003C_003E1__state)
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
			}

			[CompilerGenerated]
			private sealed class _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
			{
				private int _003C_003E1__state;

				private object _003C_003E2__current;

				public ValueCollection _003C_003E4__this;

				private List<KeyValuePair<string, T>>.Enumerator _003C_003E7__wrap1;

				object IEnumerator<object>.Current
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
				public _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__9(int _003C_003E1__state)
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
			}

			private readonly JsonPropertyDictionary<T> _parent;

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

			public T this[int index]
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			public ValueCollection(JsonPropertyDictionary<T> jsonObject)
			{
			}

			[IteratorStateMachine(typeof(JsonPropertyDictionary<>.ValueCollection._003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__9))]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			public void Add(T jsonNode)
			{
			}

			public void Clear()
			{
			}

			public bool Contains(T jsonNode)
			{
				return false;
			}

			public void CopyTo(T[] nodeArray, int index)
			{
			}

			[IteratorStateMachine(typeof(JsonPropertyDictionary<>.ValueCollection._003CGetEnumerator_003Ed__14))]
			public IEnumerator<T> GetEnumerator()
			{
				return null;
			}

			bool ICollection<T>.Remove(T node)
			{
				return false;
			}

			public int IndexOf(T item)
			{
				return 0;
			}

			public void Insert(int index, T item)
			{
			}

			public void RemoveAt(int index)
			{
			}
		}

		private const int ListToDictionaryThreshold = 9;

		private Dictionary<string, T> _propertyDictionary;

		private readonly List<KeyValuePair<string, T>> _propertyList;

		private readonly StringComparer _stringComparer;

		private KeyCollection _keyCollection;

		private ValueCollection _valueCollection;

		public List<KeyValuePair<string, T>> List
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

		public IList<string> Keys
		{
			get
			{
				return null;
			}
		}

		public IList<T> Values
		{
			get
			{
				return null;
			}
		}

		public bool IsReadOnly { get; set; }

		public T this[string propertyName]
		{
			get
			{
				return null;
			}
			[param: DisallowNull]
			set
			{
			}
		}

		public JsonPropertyDictionary(bool caseInsensitive)
		{
		}

		public JsonPropertyDictionary(bool caseInsensitive, int capacity)
		{
		}

		public void Add(string propertyName, T value)
		{
		}

		public void Add(KeyValuePair<string, T> property)
		{
		}

		public bool TryAdd(string propertyName, T value)
		{
			return false;
		}

		public void Clear()
		{
		}

		public bool ContainsKey(string propertyName)
		{
			return false;
		}

		public bool Remove(string propertyName)
		{
			return false;
		}

		public bool Contains(KeyValuePair<string, T> item)
		{
			return false;
		}

		public void CopyTo(KeyValuePair<string, T>[] array, int index)
		{
		}

		public List<KeyValuePair<string, T>>.Enumerator GetEnumerator()
		{
			return default(List<KeyValuePair<string, T>>.Enumerator);
		}

		public bool TryGetValue(string propertyName, [MaybeNullWhen(false)] out T value)
		{
			value = null;
			return false;
		}

		public T SetValue(string propertyName, T value, out bool valueAlreadyInDictionary)
		{
			valueAlreadyInDictionary = default(bool);
			return null;
		}

		private void AddValue(string propertyName, T value)
		{
		}

		internal bool TryAddValue(string propertyName, T value)
		{
			return false;
		}

		private void CreateDictionaryIfThresholdMet()
		{
		}

		internal bool ContainsValue(T value)
		{
			return false;
		}

		public KeyValuePair<string, T>? FindValue(T value)
		{
			return null;
		}

		private bool ContainsProperty(string propertyName)
		{
			return false;
		}

		private int FindValueIndex(string propertyName)
		{
			return 0;
		}

		public bool TryGetPropertyValue(string propertyName, [MaybeNullWhen(false)] out T value)
		{
			value = null;
			return false;
		}

		public bool TryRemoveProperty(string propertyName, [MaybeNullWhen(false)] out T existing)
		{
			existing = null;
			return false;
		}

		public IList<string> GetKeyCollection()
		{
			return null;
		}

		public IList<T> GetValueCollection()
		{
			return null;
		}
	}
}
