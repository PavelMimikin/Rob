using System;
using System.Runtime.CompilerServices;

namespace Framework.Network.Compression
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[AttributeUsage(AttributeTargets.Method)]
	internal class MonoPInvokeCallbackAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly Type _003CDelegateType_003Ek__BackingField;

		public Type DelegateType
		{
			[CompilerGenerated]
			get
			{
				return _003CDelegateType_003Ek__BackingField;
			}
		}

		public MonoPInvokeCallbackAttribute(Type delegateType)
		{
		}
	}
}
