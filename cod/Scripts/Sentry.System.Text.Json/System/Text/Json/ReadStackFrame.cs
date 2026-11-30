using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Converters;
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

		public object ReturnValue;

		public JsonTypeInfo JsonTypeInfo;

		public StackFrameObjectState ObjectState;

		public LargeJsonObjectExtensionDataSerializationState LargeJsonObjectExtensionDataSerializationState;

		public bool CanContainMetadata;

		public MetadataPropertyName LatestMetadataPropertyName;

		public MetadataPropertyName MetadataPropertyNames;

		public PolymorphicSerializationState PolymorphicSerializationState;

		public JsonTypeInfo PolymorphicJsonTypeInfo;

		public int PropertyIndex;

		public List<PropertyRef> PropertyRefCache;

		public ArgumentState CtorArgumentState;

		public JsonNumberHandling? NumberHandling;

		public BitArray RequiredPropertiesSet;

		public bool HasParentObject;

		public bool IsPopulating;

		public JsonTypeInfo BaseJsonTypeInfo
		{
			get
			{
				return null;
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
		public void MarkRequiredPropertyAsRead(JsonPropertyInfo propertyInfo)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InitializeRequiredPropertiesValidationState(JsonTypeInfo typeInfo)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void ValidateAllRequiredPropertiesAreRead(JsonTypeInfo typeInfo)
		{
		}
	}
}
