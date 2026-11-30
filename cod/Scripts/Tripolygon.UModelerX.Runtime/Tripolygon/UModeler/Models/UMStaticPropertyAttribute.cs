using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
	public class UMStaticPropertyAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CTypeName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string[] _003CPropertyNames_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Type _003CStaticType_003Ek__BackingField;

		public string TypeName
		{
			[CompilerGenerated]
			get
			{
				return _003CTypeName_003Ek__BackingField;
			}
		}

		public string[] PropertyNames
		{
			[CompilerGenerated]
			get
			{
				return _003CPropertyNames_003Ek__BackingField;
			}
		}

		internal Type StaticType
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticType_003Ek__BackingField;
			}
		}

		public UMStaticPropertyAttribute(string typeName, params string[] propertyNames)
		{
		}

		public UMStaticPropertyAttribute(Type staticType, params string[] propertyNames)
		{
		}

		internal bool Verify(UMPropertyDescriptor descriptor)
		{
			return false;
		}
	}
}
