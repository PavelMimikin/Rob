using System;
using System.Collections.Generic;

namespace Tripolygon.UModeler.Models
{
	internal sealed class OnPropertyChangingAttributeCollection : OnPropertyEventAttributeCollection<OnPropertyChangingAttribute>
	{
		private static readonly Dictionary<Type, OnPropertyChangingAttributeCollection> instanceByType;

		private OnPropertyChangingAttributeCollection(Type type, OnPropertyChangingAttributeCollection parent)
			: base((Type)null, (OnPropertyEventAttributeCollection<OnPropertyChangingAttribute>)null)
		{
		}

		public static OnPropertyChangingAttributeCollection Get(Type type)
		{
			return null;
		}
	}
}
