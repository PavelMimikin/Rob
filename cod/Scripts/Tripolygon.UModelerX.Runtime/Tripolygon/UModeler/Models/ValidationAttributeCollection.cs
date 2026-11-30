using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	internal sealed class ValidationAttributeCollection
	{
		private static readonly Dictionary<Type, ValidationAttributeCollection> validationsByType;

		private readonly Dictionary<PropertyInfo, ValidationAttribute[]> validationsByPropertyInfo;

		private readonly Dictionary<string, ValidationAttribute[]> validationsByPropertyName;

		private readonly Dictionary<string, PropertyInfo> propertyInfoByPropertyName;

		private readonly BindingFlags bindingFlags;

		[CompilerGenerated]
		private readonly Type _003CType_003Ek__BackingField;

		public Type Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public ValidationAttributeCollection(Type type)
		{
		}

		public static ValidationAttributeCollection Get(Type type)
		{
			return null;
		}

		public static void ValidateByInstance(object instance)
		{
		}

		public bool CorrectValue<T>(PropertyInstance instance, string propertyName, ref T value)
		{
			return false;
		}

		public void Validate(object instance)
		{
		}

		private void Validate(object instance, PropertyInfo propertyInfo)
		{
		}
	}
}
