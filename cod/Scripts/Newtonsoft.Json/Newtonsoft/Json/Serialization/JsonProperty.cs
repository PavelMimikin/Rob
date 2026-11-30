using System;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Serialization
{
	[NullableContext(2)]
	[Nullable(0)]
	public class JsonProperty
	{
		internal Required? _required;

		internal bool _hasExplicitDefaultValue;

		private object _defaultValue;

		private bool _hasGeneratedDefaultValue;

		private string _propertyName;

		internal bool _skipPropertyNameEscape;

		private Type _propertyType;

		internal JsonContract PropertyContract { get; set; }

		public string PropertyName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Type DeclaringType { get; set; }

		public int? Order { get; set; }

		public string UnderlyingName { get; set; }

		public IValueProvider ValueProvider { get; set; }

		public IAttributeProvider AttributeProvider { get; set; }

		public Type PropertyType
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public JsonConverter Converter { get; set; }

		[Obsolete("MemberConverter is obsolete. Use Converter instead.")]
		public JsonConverter MemberConverter
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool Ignored { get; set; }

		public bool Readable { get; set; }

		public bool Writable { get; set; }

		public bool HasMemberAttribute { get; set; }

		public object DefaultValue
		{
			get
			{
				return null;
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

		public bool IsRequiredSpecified
		{
			get
			{
				return false;
			}
		}

		public bool? IsReference { get; set; }

		public NullValueHandling? NullValueHandling { get; set; }

		public DefaultValueHandling? DefaultValueHandling { get; set; }

		public ReferenceLoopHandling? ReferenceLoopHandling { get; set; }

		public ObjectCreationHandling? ObjectCreationHandling { get; set; }

		public TypeNameHandling? TypeNameHandling { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public Predicate<object> ShouldSerialize
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public Predicate<object> ShouldDeserialize
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public Predicate<object> GetIsSpecified
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		[Nullable(new byte[] { 2, 1, 2 })]
		[field: Nullable(new byte[] { 2, 1, 2 })]
		public Action<object, object> SetIsSpecified
		{
			get; [param: Nullable(new byte[] { 2, 1, 2 })]
			set;
		}

		public JsonConverter ItemConverter { get; set; }

		public bool? ItemIsReference { get; set; }

		public TypeNameHandling? ItemTypeNameHandling { get; set; }

		public ReferenceLoopHandling? ItemReferenceLoopHandling { get; set; }

		internal object GetResolvedDefaultValue()
		{
			return null;
		}

		[NullableContext(1)]
		public override string ToString()
		{
			return null;
		}

		[NullableContext(1)]
		internal void WritePropertyName(JsonWriter writer)
		{
		}
	}
}
