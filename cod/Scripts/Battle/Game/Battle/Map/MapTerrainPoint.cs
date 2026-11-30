using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace Game.Battle.Map
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class MapTerrainPoint : MapPoint, IEquatable<MapTerrainPoint>
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public Vector2 Pos { get; set; }

		public MapTerrainPoint(Vector2 Pos)
			: base(default(Vector3), Dimension.Vector2)
		{
		}//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)


		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(MapTerrainPoint left, MapTerrainPoint right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(MapTerrainPoint left, MapTerrainPoint right)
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
		public sealed override bool Equals(MapPoint other)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(MapTerrainPoint other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MapTerrainPoint(MapTerrainPoint original)
			: base(default(Vector3), Dimension.Vector2)
		{
		}//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)


		[CompilerGenerated]
		public void Deconstruct(out Vector2 Pos)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			Pos = default(Vector2);
		}
	}
}
