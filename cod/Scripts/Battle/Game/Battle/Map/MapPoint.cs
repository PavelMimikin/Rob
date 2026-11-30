using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace Game.Battle.Map
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class MapPoint : IEquatable<MapPoint>
	{
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public Vector3 Position { get; set; }

		public Dimension Dimension { get; set; }

		protected MapPoint(Vector3 Position, Dimension Dimension)
		{
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(MapPoint left, MapPoint right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(MapPoint left, MapPoint right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(MapPoint other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MapPoint(MapPoint original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Vector3 Position, out Dimension Dimension)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			Position = default(Vector3);
			Dimension = default(Dimension);
		}
	}
}
