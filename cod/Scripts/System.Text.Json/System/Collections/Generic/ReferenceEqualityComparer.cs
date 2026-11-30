using System.Runtime.CompilerServices;

namespace System.Collections.Generic
{
	internal sealed class ReferenceEqualityComparer : IEqualityComparer<object>, IEqualityComparer
	{
		[CompilerGenerated]
		private static readonly ReferenceEqualityComparer _003CInstance_003Ek__BackingField;

		public static ReferenceEqualityComparer Instance
		{
			[CompilerGenerated]
			get
			{
				return _003CInstance_003Ek__BackingField;
			}
		}

		private ReferenceEqualityComparer()
		{
		}

		public new bool Equals(object x, object y)
		{
			return false;
		}

		public int GetHashCode(object obj)
		{
			return 0;
		}
	}
}
