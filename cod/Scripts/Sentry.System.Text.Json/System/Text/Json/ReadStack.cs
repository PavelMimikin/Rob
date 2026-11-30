using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json
{
	[StructLayout(LayoutKind.Auto)]
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	internal struct ReadStack
	{
		public ReadStackFrame Current;

		private ReadStackFrame[] _stack;

		private int _count;

		private int _continuationCount;

		public long BytesConsumed;

		public bool ReadAhead;

		public ReferenceResolver ReferenceResolver;

		public bool SupportContinuation;

		public string ReferenceId;

		public object PolymorphicTypeDiscriminator;

		public bool PreserveReferences;

		public ref ReadStackFrame Parent
		{
			[IsReadOnly]
			get
			{
				throw null;
			}
		}

		public JsonPropertyInfo ParentProperty
		{
			[IsReadOnly]
			get
			{
				return null;
			}
		}

		public bool IsContinuation
		{
			get
			{
				return false;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string DebuggerDisplay
		{
			get
			{
				return null;
			}
		}

		private void EnsurePushCapacity()
		{
		}

		internal void Initialize(JsonTypeInfo jsonTypeInfo, bool supportContinuation = false)
		{
		}

		public void Push()
		{
		}

		public void Pop(bool success)
		{
		}

		public JsonConverter InitializePolymorphicReEntry(JsonTypeInfo derivedJsonTypeInfo)
		{
			return null;
		}

		public JsonConverter ResumePolymorphicReEntry()
		{
			return null;
		}

		public void ExitPolymorphicConverter(bool success)
		{
		}

		public string JsonPath()
		{
			return null;
		}

		public JsonTypeInfo GetTopJsonTypeInfoWithParameterizedConstructor()
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void SetConstructorArgumentState()
		{
		}
	}
}
