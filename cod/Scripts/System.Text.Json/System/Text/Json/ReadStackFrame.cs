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
	internal struct ReadStackFrame
	{
		public JsonPropertyInfo JsonPropertyInfo;

		public StackFramePropertyState PropertyState;

		public bool UseExtensionProperty;

		public byte[] JsonPropertyName;

		public string JsonPropertyNameAsString;

		public object DictionaryKey;

		public int OriginalDepth;

		public object ReturnValue;

		public JsonTypeInfo JsonTypeInfo;

		public StackFrameObjectState ObjectState;

		public bool CanContainMetadata;

		public MetadataPropertyName LatestMetadataPropertyName;

		public MetadataPropertyName MetadataPropertyNames;

		public PolymorphicSerializationState PolymorphicSerializationState;

		public JsonTypeInfo PolymorphicJsonTypeInfo;

		public int PropertyIndex;

		public PropertyRefCacheBuilder PropertyRefCacheBuilder;

		public ArgumentState CtorArgumentState;

		public JsonNumberHandling? NumberHandling;

		public BitArray AssignedProperties;

		public bool HasParentObject;

		public bool IsPopulating;

		public JsonTypeInfo BaseJsonTypeInfo
		{
			get
			{
				return null;
			}
		}

		public void EndConstructorParameter()
		{
		}

		public void EndProperty()
		{
		}

		public void EndElement()
		{
		}

		public bool IsProcessingDictionary()
		{
			return false;
		}

		public bool IsProcessingEnumerable()
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void MarkPropertyAsRead(JsonPropertyInfo propertyInfo)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InitializePropertiesValidationState(JsonTypeInfo typeInfo)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void ValidateAllRequiredPropertiesAreRead(JsonTypeInfo typeInfo)
		{
		}
	}
}
