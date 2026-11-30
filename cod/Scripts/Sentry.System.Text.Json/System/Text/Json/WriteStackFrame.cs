using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json
{
	[StructLayout(LayoutKind.Auto)]
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	internal struct WriteStackFrame
	{
		public IEnumerator CollectionEnumerator;

		public IAsyncDisposable AsyncDisposable;

		public bool AsyncEnumeratorIsPendingCompletion;

		public JsonPropertyInfo JsonPropertyInfo;

		public bool IsWritingExtensionDataProperty;

		public JsonTypeInfo JsonTypeInfo;

		public int OriginalDepth;

		public bool ProcessedStartToken;

		public bool ProcessedEndToken;

		public StackFramePropertyState PropertyState;

		public int EnumeratorIndex;

		public string JsonPropertyNameAsString;

		public MetadataPropertyName MetadataPropertyName;

		public PolymorphicSerializationState PolymorphicSerializationState;

		public JsonTypeInfo PolymorphicTypeInfo;

		public JsonNumberHandling? NumberHandling;

		public bool IsPushedReferenceForCycleDetection;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string DebuggerDisplay
		{
			[IsReadOnly]
			get
			{
				return null;
			}
		}

		public void EndCollectionElement()
		{
		}

		public void EndDictionaryEntry()
		{
		}

		public void EndProperty()
		{
		}

		[IsReadOnly]
		public JsonTypeInfo GetNestedJsonTypeInfo()
		{
			return null;
		}

		public JsonTypeInfo InitializePolymorphicReEntry(Type runtimeType, JsonSerializerOptions options)
		{
			return null;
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
	}
}
