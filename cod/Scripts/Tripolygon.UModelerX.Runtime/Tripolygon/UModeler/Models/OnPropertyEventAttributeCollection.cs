using System;
using System.Collections.Generic;
using System.Reflection;

namespace Tripolygon.UModeler.Models
{
	internal abstract class OnPropertyEventAttributeCollection<T> : DependencyAttributeCollectionBase<T, MethodInfo> where T : OnPropertyEventAttribute
	{
		private readonly Dictionary<string, List<MethodInfo>> itemByPropertyName;

		protected OnPropertyEventAttributeCollection(Type type, OnPropertyEventAttributeCollection<T> parent)
			: base((Type)null, (DependencyAttributeCollectionBase<T, MethodInfo>)null)
		{
		}

		public void Invoke<V>(PropertyInstance instance, V value, string propertyName)
		{
		}

		protected override void OnValidate(T attribute, MethodInfo memberInfo)
		{
		}

		private static void Validate(IReadOnlyDictionary<string, ValueTuple<T, MethodInfo>[]> itemByPropertyName, BindingFlags bindingFlags, Type type)
		{
		}

		private static void ValidateMethodInfo(T attribute, MethodInfo methodInfo, PropertyInfo propertyInfo)
		{
		}
	}
}
