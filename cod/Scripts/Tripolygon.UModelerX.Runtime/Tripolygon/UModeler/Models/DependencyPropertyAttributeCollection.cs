using System;
using System.Collections.Generic;
using System.Reflection;

namespace Tripolygon.UModeler.Models
{
	internal sealed class DependencyPropertyAttributeCollection : DependencyAttributeCollectionBase<DependencyPropertyAttribute>
	{
		private static readonly Dictionary<Type, DependencyPropertyAttributeCollection> instanceByType;

		private DependencyPropertyAttributeCollection(Type type, DependencyPropertyAttributeCollection parent)
			: base((Type)null)
		{
		}

		public static DependencyPropertyAttributeCollection Get(Type type)
		{
			return null;
		}

		protected override void OnValidate(DependencyPropertyAttribute attribute, MemberInfo memberInfo)
		{
		}

		private static void Validate(DependencyPropertyAttribute attribute, MemberInfo memberInfo)
		{
		}

		private static void ValidateMethodInfo(DependencyPropertyAttribute attribute, MethodInfo methodInfo)
		{
		}

		private static string GetPreferredMethodName(DependencyPropertyAttribute attribute)
		{
			return null;
		}
	}
}
