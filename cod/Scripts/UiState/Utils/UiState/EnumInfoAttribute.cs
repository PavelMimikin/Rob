using System;
using System.Runtime.CompilerServices;

namespace Utils.UiState
{
	[AttributeUsage(AttributeTargets.Field)]
	public class EnumInfoAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly Type _003CEnum_003Ek__BackingField;

		public Type Enum
		{
			[CompilerGenerated]
			get
			{
				return _003CEnum_003Ek__BackingField;
			}
		}

		public EnumInfoAttribute(Type @enum)
		{
		}
	}
}
