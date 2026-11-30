using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	[AttributeUsage(AttributeTargets.Class)]
	public class PriorityAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly int _003CPriority_003Ek__BackingField;

		public int Priority
		{
			[CompilerGenerated]
			get
			{
				return _003CPriority_003Ek__BackingField;
			}
		}

		public PriorityAttribute(int priority)
		{
		}

		public static int GetPriority(Type type)
		{
			return 0;
		}

		public static int GetPriority(MemberInfo memberInfo)
		{
			return 0;
		}
	}
}
