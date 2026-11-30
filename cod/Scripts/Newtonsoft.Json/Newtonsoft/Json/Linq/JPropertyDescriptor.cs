using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Linq
{
	[NullableContext(1)]
	[Nullable(0)]
	public class JPropertyDescriptor : PropertyDescriptor
	{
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

		protected override int NameHashCode
		{
			get
			{
				return 0;
			}
		}

		public JPropertyDescriptor(string name)
			: base((string)null, (Attribute[])null)
		{
		}

		private static JObject CastInstance(object instance)
		{
			return null;
		}

		public override bool CanResetValue(object component)
		{
			return false;
		}

		[NullableContext(2)]
		public override object GetValue(object component)
		{
			return null;
		}

		public override void ResetValue(object component)
		{
		}

		[NullableContext(2)]
		public override void SetValue(object component, object value)
		{
		}

		public override bool ShouldSerializeValue(object component)
		{
			return false;
		}
	}
}
