using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class ReferenceHandler
	{
		internal ReferenceHandlingStrategy HandlingStrategy;

		[CompilerGenerated]
		private static readonly ReferenceHandler _003CPreserve_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ReferenceHandler _003CIgnoreCycles_003Ek__BackingField;

		public static ReferenceHandler Preserve
		{
			[CompilerGenerated]
			get
			{
				return _003CPreserve_003Ek__BackingField;
			}
		}

		public static ReferenceHandler IgnoreCycles
		{
			[CompilerGenerated]
			get
			{
				return _003CIgnoreCycles_003Ek__BackingField;
			}
		}

		public abstract ReferenceResolver CreateResolver();

		internal virtual ReferenceResolver CreateResolver(bool writing)
		{
			return null;
		}
	}
	internal sealed class ReferenceHandler<T> : ReferenceHandler where T : ReferenceResolver, new()
	{
		[NullableContext(1)]
		public override ReferenceResolver CreateResolver()
		{
			return null;
		}
	}
}
