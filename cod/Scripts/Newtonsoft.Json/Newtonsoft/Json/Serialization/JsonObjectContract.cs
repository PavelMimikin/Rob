using System;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Serialization
{
	[NullableContext(2)]
	[Nullable(0)]
	public class JsonObjectContract : JsonContainerContract
	{
		[Nullable(1)]
		[CompilerGenerated]
		private readonly JsonPropertyCollection _003CProperties_003Ek__BackingField;

		internal bool ExtensionDataIsJToken;

		private bool? _hasRequiredOrDefaultValueProperties;

		[Nullable(new byte[] { 2, 1 })]
		private ObjectConstructor<object> _overrideCreator;

		[Nullable(new byte[] { 2, 1 })]
		private ObjectConstructor<object> _parameterizedCreator;

		private JsonPropertyCollection _creatorParameters;

		private Type _extensionDataValueType;

		public MemberSerialization MemberSerialization { get; set; }

		public MissingMemberHandling? MissingMemberHandling { get; set; }

		public Required? ItemRequired { get; set; }

		public NullValueHandling? ItemNullValueHandling { get; set; }

		[Nullable(1)]
		public JsonPropertyCollection Properties
		{
			[NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003CProperties_003Ek__BackingField;
			}
		}

		[Nullable(1)]
		public JsonPropertyCollection CreatorParameters
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		public ObjectConstructor<object> OverrideCreator
		{
			get
			{
				return null;
			}
			[param: Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		internal ObjectConstructor<object> ParameterizedCreator
		{
			get
			{
				return null;
			}
			[param: Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		public ExtensionDataSetter ExtensionDataSetter { get; set; }

		public ExtensionDataGetter ExtensionDataGetter { get; set; }

		public Type ExtensionDataValueType
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Nullable(new byte[] { 2, 1, 1 })]
		[field: Nullable(new byte[] { 2, 1, 1 })]
		public Func<string, string> ExtensionDataNameResolver
		{
			get; [param: Nullable(new byte[] { 2, 1, 1 })]
			set;
		}

		internal bool HasRequiredOrDefaultValueProperties
		{
			get
			{
				return false;
			}
		}

		[NullableContext(1)]
		public JsonObjectContract(Type underlyingType)
			: base(null)
		{
		}

		[NullableContext(1)]
		internal object GetUninitializedObject()
		{
			return null;
		}
	}
}
