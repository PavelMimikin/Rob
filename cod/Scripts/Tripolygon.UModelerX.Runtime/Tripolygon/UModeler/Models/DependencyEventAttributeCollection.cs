using System;
using System.Collections.Generic;
using System.Reflection;

namespace Tripolygon.UModeler.Models
{
	internal sealed class DependencyEventAttributeCollection : DependencyAttributeCollectionBase<DependencyEventAttribute>
	{
		private static readonly Dictionary<Type, DependencyEventAttributeCollection> instanceByType;

		private DependencyEventAttributeCollection(Type type, DependencyEventAttributeCollection parent)
			: base((Type)null)
		{
		}

		public static DependencyEventAttributeCollection Get(Type type)
		{
			return null;
		}

		protected override void OnValidate(DependencyEventAttribute attribute, MemberInfo memberInfo)
		{
		}

		private static void Validate(DependencyEventAttribute attribute, MemberInfo memberInfo)
		{
		}

		private static void ValidateMethodInfo(DependencyEventAttribute attribute, MethodInfo methodInfo)
		{
		}

		private static string GetPreferredMethodName(DependencyEventAttribute attribute)
		{
			return null;
		}
	}
}
