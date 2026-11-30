using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
	public sealed class DependencyPropertyAttribute : DependencyAttributeBase
	{
		[CompilerGenerated]
		private readonly string _003CSourceName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CPropertyName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Type _003CStaticType_003Ek__BackingField;

		public string SourceName
		{
			[CompilerGenerated]
			get
			{
				return _003CSourceName_003Ek__BackingField;
			}
		}

		public string PropertyName
		{
			[CompilerGenerated]
			get
			{
				return _003CPropertyName_003Ek__BackingField;
			}
		}

		public override object TypeId
		{
			get
			{
				return null;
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

		public DependencyPropertyAttribute(string propertyName)
		{
		}

		public DependencyPropertyAttribute(string sourceName, string propertyName)
		{
		}

		public DependencyPropertyAttribute(Type staticType, string propertyName)
		{
		}
	}
}
