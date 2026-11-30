using System;
using System.Collections.Generic;
using System.Reflection;

namespace Tripolygon.UModeler.Models
{
	internal sealed class DisposeAttributeCollection : DependencyAttributeCollectionBase<ManagedAttribute>
	{
		private static readonly Dictionary<Type, DisposeAttributeCollection> instanceByType;

		private DisposeAttributeCollection(Type type, DisposeAttributeCollection parent)
			: base((Type)null)
		{
		}

		public static DisposeAttributeCollection Get(Type type)
		{
			return null;
		}

		public static void Invoke(PropertyInstance instance)
		{
		}

		protected override bool Predicate(ManagedAttribute attribute)
		{
			return false;
		}

		protected override void OnValidate(ManagedAttribute attribute, MemberInfo memberInfo)
		{
		}

		private static void ValidateFieldInfo(ManagedAttribute attribute, FieldInfo fieldInfo)
		{
		}

		private static void ValidateMethodInfo(ManagedAttribute attribute, MethodInfo methodInfo)
		{
		}

		private void InvokeMethod(PropertyInstance instance)
		{
		}

		private void InvokeMethod(PropertyInstance instance, MemberInfo memberInfo)
		{
		}
	}
}
