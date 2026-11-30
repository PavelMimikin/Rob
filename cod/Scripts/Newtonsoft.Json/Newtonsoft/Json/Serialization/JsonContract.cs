using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace Newtonsoft.Json.Serialization
{
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class JsonContract
	{
		internal bool IsNullable;

		internal bool IsConvertable;

		internal bool IsEnum;

		internal Type NonNullableUnderlyingType;

		internal ReadType InternalReadType;

		internal JsonContractType ContractType;

		internal bool IsReadOnlyOrFixedSize;

		internal bool IsSealed;

		internal bool IsInstantiable;

		[Nullable(new byte[] { 2, 1 })]
		private List<SerializationCallback> _onDeserializedCallbacks;

		[Nullable(new byte[] { 2, 1 })]
		private List<SerializationCallback> _onDeserializingCallbacks;

		[Nullable(new byte[] { 2, 1 })]
		private List<SerializationCallback> _onSerializedCallbacks;

		[Nullable(new byte[] { 2, 1 })]
		private List<SerializationCallback> _onSerializingCallbacks;

		[Nullable(new byte[] { 2, 1 })]
		private List<SerializationErrorCallback> _onErrorCallbacks;

		private Type _createdType;

		[CompilerGenerated]
		private readonly Type _003CUnderlyingType_003Ek__BackingField;

		public Type UnderlyingType
		{
			[CompilerGenerated]
			get
			{
				return _003CUnderlyingType_003Ek__BackingField;
			}
		}

		public Type CreatedType
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool? IsReference { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public JsonConverter Converter
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public JsonConverter InternalConverter
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			internal set;
		}

		public IList<SerializationCallback> OnDeserializedCallbacks
		{
			get
			{
				return null;
			}
		}

		public IList<SerializationCallback> OnDeserializingCallbacks
		{
			get
			{
				return null;
			}
		}

		public IList<SerializationCallback> OnSerializedCallbacks
		{
			get
			{
				return null;
			}
		}

		public IList<SerializationCallback> OnSerializingCallbacks
		{
			get
			{
				return null;
			}
		}

		public IList<SerializationErrorCallback> OnErrorCallbacks
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public Func<object> DefaultCreator
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public bool DefaultCreatorNonPublic { get; set; }

		internal JsonContract(Type underlyingType)
		{
		}

		internal void InvokeOnSerializing(object o, StreamingContext context)
		{
		}

		internal void InvokeOnSerialized(object o, StreamingContext context)
		{
		}

		internal void InvokeOnDeserializing(object o, StreamingContext context)
		{
		}

		internal void InvokeOnDeserialized(object o, StreamingContext context)
		{
		}

		internal void InvokeOnError(object o, StreamingContext context, ErrorContext errorContext)
		{
		}

		internal static SerializationCallback CreateSerializationCallback(MethodInfo callbackMethodInfo)
		{
			return null;
		}

		internal static SerializationErrorCallback CreateSerializationErrorCallback(MethodInfo callbackMethodInfo)
		{
			return null;
		}
	}
}
