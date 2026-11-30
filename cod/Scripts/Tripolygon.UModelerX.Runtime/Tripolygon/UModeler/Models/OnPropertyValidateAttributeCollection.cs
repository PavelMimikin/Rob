using System;
using System.Collections.Generic;

namespace Tripolygon.UModeler.Models
{
	internal sealed class OnPropertyValidateAttributeCollection : OnPropertyEventAttributeCollection<OnPropertyValidateAttribute>
	{
		private static readonly Dictionary<Type, OnPropertyValidateAttributeCollection> instanceByType;

		private OnPropertyValidateAttributeCollection(Type type, OnPropertyValidateAttributeCollection parent)
			: base((Type)null, (OnPropertyEventAttributeCollection<OnPropertyValidateAttribute>)null)
		{
		}

		public static OnPropertyValidateAttributeCollection Get(Type type)
		{
			return null;
		}
	}
}
