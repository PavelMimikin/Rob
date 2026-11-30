using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.Universal
{
	[AttributeUsage(AttributeTargets.Class)]
	public class SupportedOnRendererAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly Type[] _003CrendererTypes_003Ek__BackingField;

		public Type[] rendererTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CrendererTypes_003Ek__BackingField;
			}
		}

		public SupportedOnRendererAttribute(Type renderer)
		{
		}

		public SupportedOnRendererAttribute(params Type[] renderers)
		{
		}
	}
}
