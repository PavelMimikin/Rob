using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Tripolygon.UModeler.Models
{
	internal sealed class InitializeAttributeCollection : DependencyAttributeCollectionBase<ManagedAttribute>
	{
		private class Initializer : IDisposable
		{
			private readonly PropertyInstance instance;

			public Initializer(PropertyInstance instance)
			{
			}

			public void Dispose()
			{
			}
		}

		private static readonly Dictionary<Type, InitializeAttributeCollection> instanceByType;

		private readonly InitializeAttributeCollection[] items;

		private InitializeAttributeCollection(Type type, InitializeAttributeCollection parent)
			: base((Type)null)
		{
		}

		public static InitializeAttributeCollection Get(Type type)
		{
			return null;
		}

		public static IDisposable Invoke(PropertyInstance instance)
		{
			return null;
		}

		protected override bool Predicate(ManagedAttribute attribute)
		{
			return false;
		}

		protected override void OnValidate(ManagedAttribute attribute, MemberInfo memberInfo)
		{
		}

		private static ref InitializeAttributeCollection[] Initialize([In][IsReadOnly] ref InitializeAttributeCollection[] items, InitializeAttributeCollection current)
		{
			throw null;
		}

		private static void ValidateFieldInfo(ManagedAttribute attribute, FieldInfo fieldInfo)
		{
		}

		private static void ValidateMethodInfo(ManagedAttribute attribute, MethodInfo methodInfo)
		{
		}

		private void InvokMethod(PropertyInstance instance)
		{
		}

		private void InvokMethod(PropertyInstance instance, MemberInfo memberInfo)
		{
		}
	}
}
