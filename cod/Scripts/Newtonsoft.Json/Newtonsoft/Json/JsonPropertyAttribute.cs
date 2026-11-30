using System;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json
{
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
	public sealed class JsonPropertyAttribute : Attribute
	{
		internal NullValueHandling? _nullValueHandling;

		internal DefaultValueHandling? _defaultValueHandling;

		internal ReferenceLoopHandling? _referenceLoopHandling;

		internal ObjectCreationHandling? _objectCreationHandling;

		internal TypeNameHandling? _typeNameHandling;

		internal bool? _isReference;

		internal int? _order;

		internal Required? _required;

		internal bool? _itemIsReference;

		internal ReferenceLoopHandling? _itemReferenceLoopHandling;

		internal TypeNameHandling? _itemTypeNameHandling;

		public Type ItemConverterType { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public object[] ItemConverterParameters
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public Type NamingStrategyType { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public object[] NamingStrategyParameters
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public NullValueHandling NullValueHandling
		{
			get
			{
				return NullValueHandling.Include;
			}
			set
			{
			}
		}

		public DefaultValueHandling DefaultValueHandling
		{
			get
			{
				return DefaultValueHandling.Include;
			}
			set
			{
			}
		}

		public ReferenceLoopHandling ReferenceLoopHandling
		{
			get
			{
				return ReferenceLoopHandling.Error;
			}
			set
			{
			}
		}

		public ObjectCreationHandling ObjectCreationHandling
		{
			get
			{
				return ObjectCreationHandling.Auto;
			}
			set
			{
			}
		}

		public TypeNameHandling TypeNameHandling
		{
			get
			{
				return TypeNameHandling.None;
			}
			set
			{
			}
		}

		public bool IsReference
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int Order
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public Required Required
		{
			get
			{
				return Required.Default;
			}
			set
			{
			}
		}

		public string PropertyName { get; set; }

		public ReferenceLoopHandling ItemReferenceLoopHandling
		{
			get
			{
				return ReferenceLoopHandling.Error;
			}
			set
			{
			}
		}

		public TypeNameHandling ItemTypeNameHandling
		{
			get
			{
				return TypeNameHandling.None;
			}
			set
			{
			}
		}

		public bool ItemIsReference
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public JsonPropertyAttribute()
		{
		}

		[NullableContext(1)]
		public JsonPropertyAttribute(string propertyName)
		{
		}
	}
}
