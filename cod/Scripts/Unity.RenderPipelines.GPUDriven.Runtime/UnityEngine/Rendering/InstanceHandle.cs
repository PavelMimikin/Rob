using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering
{
	internal struct InstanceHandle : IEquatable<InstanceHandle>, IComparable<InstanceHandle>
	{
		public static readonly InstanceHandle Invalid;

		public int index
		{
			[IsReadOnly]
			get;
			private set; }

		public int instanceIndex
		{
			get
			{
				return 0;
			}
		}

		public InstanceType type
		{
			get
			{
				return InstanceType.MeshRenderer;
			}
		}

		public bool valid
		{
			get
			{
				return false;
			}
		}

		public static InstanceHandle Create(int instanceIndex, InstanceType instanceType)
		{
			return default(InstanceHandle);
		}

		public static InstanceHandle FromInt(int value)
		{
			return default(InstanceHandle);
		}

		public bool Equals(InstanceHandle other)
		{
			return false;
		}

		public int CompareTo(InstanceHandle other)
		{
			return 0;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
