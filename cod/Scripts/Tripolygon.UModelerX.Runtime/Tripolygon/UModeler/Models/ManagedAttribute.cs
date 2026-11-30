using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Field)]
	public class ManagedAttribute : DependencyAttributeBase
	{
		[CompilerGenerated]
		private readonly bool _003CCanInitialize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanDispose_003Ek__BackingField;

		public bool CanInitialize
		{
			[CompilerGenerated]
			get
			{
				return _003CCanInitialize_003Ek__BackingField;
			}
		}

		public bool CanDispose
		{
			[CompilerGenerated]
			get
			{
				return _003CCanDispose_003Ek__BackingField;
			}
		}

		public ManagedAttribute()
		{
		}

		protected ManagedAttribute(bool canInitialize, bool canDispose)
		{
		}
	}
}
