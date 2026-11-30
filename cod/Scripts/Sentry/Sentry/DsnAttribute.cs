using System;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Assembly)]
	public class DsnAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CDsn_003Ek__BackingField;

		public string Dsn
		{
			[CompilerGenerated]
			get
			{
				return _003CDsn_003Ek__BackingField;
			}
		}

		public DsnAttribute(string dsn)
		{
		}
	}
}
