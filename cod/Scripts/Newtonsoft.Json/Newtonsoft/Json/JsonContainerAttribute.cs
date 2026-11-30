using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json
{
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
	public abstract class JsonContainerAttribute : Attribute
	{
		internal bool? _isReference;

		internal bool? _itemIsReference;

		internal ReferenceLoopHandling? _itemReferenceLoopHandling;

		internal TypeNameHandling? _itemTypeNameHandling;

		private Type _namingStrategyType;

		[Nullable(new byte[] { 2, 1 })]
		private object[] _namingStrategyParameters;

		public string Id { get; set; }

		public string Title { get; set; }

		public string Description { get; set; }

		public Type ItemConverterType { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public object[] ItemConverterParameters
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public Type NamingStrategyType
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		public object[] NamingStrategyParameters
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

		internal NamingStrategy NamingStrategyInstance { get; set; }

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

		protected JsonContainerAttribute()
		{
		}

		[NullableContext(1)]
		protected JsonContainerAttribute(string id)
		{
		}
	}
}
