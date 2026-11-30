using System;
using System.ComponentModel;
using System.Reflection;

namespace Tripolygon.UModeler.Models
{
	internal class InternalChildPropertyDescriptor : PropertyDescriptor
	{
		private readonly PropertyInfo propertyInfo;

		public override Type ComponentType
		{
			get
			{
				return null;
			}
		}

		public override bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		public override Type PropertyType
		{
			get
			{
				return null;
			}
		}

		public override string DisplayName
		{
			get
			{
				return null;
			}
		}

		public override string Description
		{
			get
			{
				return null;
			}
		}

		public override bool IsBrowsable
		{
			get
			{
				return false;
			}
		}

		public InternalChildPropertyDescriptor(PropertyInfo propertyInfo)
			: base((string)null, (Attribute[])null)
		{
		}

		public override object GetValue(object component)
		{
			return null;
		}

		public override void SetValue(object component, object value)
		{
		}

		public override bool CanResetValue(object component)
		{
			return false;
		}

		public override void ResetValue(object component)
		{
		}

		public override bool ShouldSerializeValue(object component)
		{
			return false;
		}
	}
}
