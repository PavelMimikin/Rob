using System;
using System.Collections.Generic;

namespace Tripolygon.UModeler.Models
{
	internal sealed class OnPropertyChangedAttributeCollection : OnPropertyEventAttributeCollection<OnPropertyChangedAttribute>
	{
		private static readonly Dictionary<Type, OnPropertyChangedAttributeCollection> instanceByType;

		private OnPropertyChangedAttributeCollection(Type type, OnPropertyChangedAttributeCollection parent)
			: base((Type)null, (OnPropertyEventAttributeCollection<OnPropertyChangedAttribute>)null)
		{
		}

		public static OnPropertyChangedAttributeCollection Get(Type type)
		{
			return null;
		}
	}
}
