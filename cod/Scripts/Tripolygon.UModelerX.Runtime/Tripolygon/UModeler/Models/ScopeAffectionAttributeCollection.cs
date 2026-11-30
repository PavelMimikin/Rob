using System;
using System.Collections.Generic;
using System.Reflection;

namespace Tripolygon.UModeler.Models
{
	internal sealed class ScopeAffectionAttributeCollection : DependencyAttributeCollectionBase<ScopeAffectionAttribute>
	{
		private static readonly Dictionary<Type, ScopeAffectionAttributeCollection> instanceByType;

		private ScopeAffectionAttributeCollection(Type type, ScopeAffectionAttributeCollection parent)
			: base((Type)null)
		{
		}

		public static ScopeAffectionAttributeCollection Get(Type type)
		{
			return null;
		}

		protected override void OnValidate(ScopeAffectionAttribute attribute, MemberInfo memberInfo)
		{
		}
	}
}
