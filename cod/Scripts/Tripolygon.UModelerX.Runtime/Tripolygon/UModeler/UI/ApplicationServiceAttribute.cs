using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModeler.UI
{
	[AttributeUsage(AttributeTargets.Class)]
	public class ApplicationServiceAttribute : Attribute
	{
		private RuntimePlatform[] platforms;

		[CompilerGenerated]
		private readonly Type[] _003CServiceTypes_003Ek__BackingField;

		public Type[] ServiceTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CServiceTypes_003Ek__BackingField;
			}
		}

		public Type Scope { get; set; }

		public int Order { get; set; }

		public bool AllowNull { get; set; }

		public Type ElementType { get; set; }

		public RuntimePlatform[] Platforms
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ApplicationServiceAttribute(params Type[] serviceTypes)
		{
		}
	}
}
