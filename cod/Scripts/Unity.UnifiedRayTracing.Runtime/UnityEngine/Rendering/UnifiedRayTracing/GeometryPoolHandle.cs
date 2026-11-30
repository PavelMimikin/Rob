using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.UnifiedRayTracing
{
	internal struct GeometryPoolHandle : IEquatable<GeometryPoolHandle>
	{
		public int index;

		public static readonly GeometryPoolHandle Invalid;

		public bool valid
		{
			[IsReadOnly]
			get
			{
				return false;
			}
		}

		public bool Equals(GeometryPoolHandle other)
		{
			return false;
		}
	}
}
