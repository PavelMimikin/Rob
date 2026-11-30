using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	[NullableContext(2)]
	[Nullable(0)]
	public class JsonDictionaryContract : JsonContainerContract
	{
		[CompilerGenerated]
		private readonly Type _003CDictionaryKeyType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Type _003CDictionaryValueType_003Ek__BackingField;

		private readonly Type _genericCollectionDefinitionType;

		private Type _genericWrapperType;

		[Nullable(new byte[] { 2, 1 })]
		private ObjectConstructor<object> _genericWrapperCreator;

		[Nullable(new byte[] { 2, 1 })]
		private Func<object> _genericTemporaryDictionaryCreator;

		[CompilerGenerated]
		private readonly bool _003CShouldCreateWrapper_003Ek__BackingField;

		private readonly ConstructorInfo _parameterizedConstructor;

		[Nullable(new byte[] { 2, 1 })]
		private ObjectConstructor<object> _overrideCreator;

		[Nullable(new byte[] { 2, 1 })]
		private ObjectConstructor<object> _parameterizedCreator;

		[Nullable(new byte[] { 2, 1, 1 })]
		[field: Nullable(new byte[] { 2, 1, 1 })]
		public Func<string, string> DictionaryKeyResolver
		{
			get; [param: Nullable(new byte[] { 2, 1, 1 })]
			set;
		}

		public Type DictionaryKeyType
		{
			[CompilerGenerated]
			get
			{
				return _003CDictionaryKeyType_003Ek__BackingField;
			}
		}

		public Type DictionaryValueType
		{
			[CompilerGenerated]
			get
			{
				return _003CDictionaryValueType_003Ek__BackingField;
			}
		}

		internal JsonContract KeyContract { get; set; }

		internal bool ShouldCreateWrapper
		{
			[CompilerGenerated]
			get
			{
				return _003CShouldCreateWrapper_003Ek__BackingField;
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		internal ObjectConstructor<object> ParameterizedCreator
		{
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

		public bool HasParameterizedCreator { get; set; }

		internal bool HasParameterizedCreatorInternal
		{
			get
			{
				return false;
			}
		}

		[NullableContext(1)]
		public JsonDictionaryContract(Type underlyingType)
			: base(null)
		{
		}

		[NullableContext(1)]
		internal IWrappedDictionary CreateWrapper(object dictionary)
		{
			return null;
		}

		[NullableContext(1)]
		internal IDictionary CreateTemporaryDictionary()
		{
			return null;
		}
	}
}
