using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Localization.PropertyVariants
{
	[AttributeUsage(AttributeTargets.Class)]
	public class CustomTrackedObjectAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly Type _003CObjectType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CSupportsInheritedTypes_003Ek__BackingField;

		internal Type ObjectType
		{
			[CompilerGenerated]
			get
			{
				return _003CObjectType_003Ek__BackingField;
			}
		}

		internal bool SupportsInheritedTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CSupportsInheritedTypes_003Ek__BackingField;
			}
		}

		public CustomTrackedObjectAttribute(Type type, bool supportsInheritedTypes)
		{
		}
	}
}
