using System;
using System.Runtime.CompilerServices;

namespace DevToDev.Core.External.Tools.Inject.Bindings
{
	internal class BindingIdentifier
	{
		[CompilerGenerated]
		private readonly Type _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CKey_003Ek__BackingField;

		public Type Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return _003CKey_003Ek__BackingField;
			}
		}

		public BindingIdentifier(Type type, string key)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
