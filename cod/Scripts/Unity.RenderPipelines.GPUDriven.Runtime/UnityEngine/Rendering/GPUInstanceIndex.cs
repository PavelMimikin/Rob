using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering
{
	internal struct GPUInstanceIndex : IEquatable<GPUInstanceIndex>, IComparable<GPUInstanceIndex>
	{
		public static readonly GPUInstanceIndex Invalid;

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

		public bool Equals(GPUInstanceIndex other)
		{
			return false;
		}

		public int CompareTo(GPUInstanceIndex other)
		{
			return 0;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
