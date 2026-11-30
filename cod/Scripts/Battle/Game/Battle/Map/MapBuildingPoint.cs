using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace Game.Battle.Map
{
	public class MapBuildingPoint : MapPoint, IEquatable<MapBuildingPoint>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public IBuildingMapMarkerModel Building { get; set; }

		public MapBuildingPoint(IBuildingMapMarkerModel Building)
			: base(default(Vector3), Dimension.Vector2)
		{
		}//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)


		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(MapBuildingPoint left, MapBuildingPoint right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(MapBuildingPoint left, MapBuildingPoint right)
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
		public virtual bool Equals(MapBuildingPoint other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MapBuildingPoint([System.Runtime.CompilerServices.Nullable(1)] MapBuildingPoint original)
			: base(default(Vector3), Dimension.Vector2)
		{
		}//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)


		[CompilerGenerated]
		public void Deconstruct(out IBuildingMapMarkerModel Building)
		{
			Building = null;
		}
	}
}
