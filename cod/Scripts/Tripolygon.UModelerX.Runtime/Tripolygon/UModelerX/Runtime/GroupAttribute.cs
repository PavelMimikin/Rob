using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	[AttributeUsage(AttributeTargets.Class)]
	public class GroupAttribute : Attribute
	{
		public const string Basic = "Basic";

		[CompilerGenerated]
		private readonly string _003CGroup_003Ek__BackingField;

		public string Group
		{
			[CompilerGenerated]
			get
			{
				return _003CGroup_003Ek__BackingField;
			}
		}

		public GroupAttribute(object group)
		{
		}

		public static string GetGroup(Type type)
		{
			return null;
		}
	}
}
