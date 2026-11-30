using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class JsonPolymorphismOptions
	{
		private sealed class DerivedTypeList : ConfigurationList<JsonDerivedType>
		{
			private readonly JsonPolymorphismOptions _parent;

			public override bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			public DerivedTypeList(JsonPolymorphismOptions parent)
				: base((IEnumerable<JsonDerivedType>)null)
			{
			}

			protected override void OnCollectionModifying()
			{
			}
		}

		private DerivedTypeList _derivedTypes;

		private bool _ignoreUnrecognizedTypeDiscriminators;

		private JsonUnknownDerivedTypeHandling _unknownDerivedTypeHandling;

		private string _typeDiscriminatorPropertyName;

		public IList<JsonDerivedType> DerivedTypes
		{
			get
			{
				return null;
			}
		}

		public bool IgnoreUnrecognizedTypeDiscriminators
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public JsonUnknownDerivedTypeHandling UnknownDerivedTypeHandling
		{
			get
			{
				return JsonUnknownDerivedTypeHandling.FailSerialization;
			}
			set
			{
			}
		}

		public string TypeDiscriminatorPropertyName
		{
			get
			{
				return null;
			}
			[param: AllowNull]
			set
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		internal JsonTypeInfo DeclaringTypeInfo { get; set; }

		private void VerifyMutable()
		{
		}

		internal static JsonPolymorphismOptions CreateFromAttributeDeclarations(Type baseType)
		{
			return null;
		}
	}
}
