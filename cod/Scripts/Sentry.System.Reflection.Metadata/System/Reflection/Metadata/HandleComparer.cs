using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	internal sealed class HandleComparer : IEqualityComparer<System.Reflection.Metadata.Handle>, IComparer<System.Reflection.Metadata.Handle>, IEqualityComparer<EntityHandle>, IComparer<EntityHandle>
	{
		private static readonly HandleComparer s_default;

		[Nullable(1)]
		public static HandleComparer Default
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		private HandleComparer()
		{
		}

		public bool Equals(System.Reflection.Metadata.Handle x, System.Reflection.Metadata.Handle y)
		{
			return false;
		}

		public bool Equals(EntityHandle x, EntityHandle y)
		{
			return false;
		}

		public int GetHashCode(System.Reflection.Metadata.Handle obj)
		{
			return 0;
		}

		public int GetHashCode(EntityHandle obj)
		{
			return 0;
		}

		public int Compare(System.Reflection.Metadata.Handle x, System.Reflection.Metadata.Handle y)
		{
			return 0;
		}

		public int Compare(EntityHandle x, EntityHandle y)
		{
			return 0;
		}
	}
}
