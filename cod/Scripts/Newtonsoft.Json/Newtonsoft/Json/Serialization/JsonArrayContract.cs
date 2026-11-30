using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	[NullableContext(2)]
	[Nullable(0)]
	public class JsonArrayContract : JsonContainerContract
	{
		[CompilerGenerated]
		private readonly Type _003CCollectionItemType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsMultidimensionalArray_003Ek__BackingField;

		private readonly Type _genericCollectionDefinitionType;

		private Type _genericWrapperType;

		[Nullable(new byte[] { 2, 1 })]
		private ObjectConstructor<object> _genericWrapperCreator;

		[Nullable(new byte[] { 2, 1 })]
		private Func<object> _genericTemporaryCollectionCreator;

		[CompilerGenerated]
		private readonly bool _003CIsArray_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CShouldCreateWrapper_003Ek__BackingField;

		private readonly ConstructorInfo _parameterizedConstructor;

		[Nullable(new byte[] { 2, 1 })]
		private ObjectConstructor<object> _parameterizedCreator;

		[Nullable(new byte[] { 2, 1 })]
		private ObjectConstructor<object> _overrideCreator;

		public Type CollectionItemType
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionItemType_003Ek__BackingField;
			}
		}

		public bool IsMultidimensionalArray
		{
			[CompilerGenerated]
			get
			{
				return _003CIsMultidimensionalArray_003Ek__BackingField;
			}
		}

		internal bool IsArray
		{
			[CompilerGenerated]
			get
			{
				return _003CIsArray_003Ek__BackingField;
			}
		}

		internal bool ShouldCreateWrapper
		{
			[CompilerGenerated]
			get
			{
				return _003CShouldCreateWrapper_003Ek__BackingField;
			}
		}

		internal bool CanDeserialize { get; private set; }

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
		public JsonArrayContract(Type underlyingType)
			: base(null)
		{
		}

		[NullableContext(1)]
		internal IWrappedCollection CreateWrapper(object list)
		{
			return null;
		}

		[NullableContext(1)]
		internal IList CreateTemporaryCollection()
		{
			return null;
		}

		[NullableContext(1)]
		private void StoreFSharpListCreatorIfNecessary(Type underlyingType)
		{
		}
	}
}
