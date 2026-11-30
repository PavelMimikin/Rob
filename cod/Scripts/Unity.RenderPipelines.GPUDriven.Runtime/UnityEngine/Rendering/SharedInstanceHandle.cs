using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering
{
	internal struct SharedInstanceHandle : IEquatable<SharedInstanceHandle>, IComparable<SharedInstanceHandle>
	{
		public static readonly SharedInstanceHandle Invalid;

		public int index
		{
			[IsReadOnly]
			get;
			set; }

		public bool valid
		{
			get
			{
				return false;
			}
		}

		public bool Equals(SharedInstanceHandle other)
		{
			return false;
		}

		public int CompareTo(SharedInstanceHandle other)
		{
			return 0;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
