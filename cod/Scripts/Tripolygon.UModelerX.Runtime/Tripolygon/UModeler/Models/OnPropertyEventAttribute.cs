using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public abstract class OnPropertyEventAttribute : DependencyAttributeBase
	{
		[CompilerGenerated]
		private readonly string _003CPropertyName_003Ek__BackingField;

		public string PropertyName
		{
			[CompilerGenerated]
			get
			{
				return _003CPropertyName_003Ek__BackingField;
			}
		}

		public OnPropertyEventAttribute(string propertyName)
		{
		}

		internal string GetPreferredMethodNameInternal(PropertyInfo propertyInfo)
		{
			return null;
		}

		protected abstract string GetPreferredMethodName(PropertyInfo propertyInfo);
	}
}
