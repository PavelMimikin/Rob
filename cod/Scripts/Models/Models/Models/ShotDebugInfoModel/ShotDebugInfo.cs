using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.HitBox.Data;

namespace Models.Models.ShotDebugInfoModel
{
	public class ShotDebugInfo : IEquatable<ShotDebugInfo>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public long TickIndex { get; set; }

		public Vector3 Position { get; set; }

		public Vector3 LookDirection { get; set; }

		public ShotPartDebugInfo[] Parts { get; set; }

		public HitBoxShapesData HitBoxShapesData { get; set; }

		public ShotDebugInfo(long TickIndex, Vector3 Position, Vector3 LookDirection, ShotPartDebugInfo[] Parts, HitBoxShapesData HitBoxShapesData)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(ShotDebugInfo left, ShotDebugInfo right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ShotDebugInfo left, ShotDebugInfo right)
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
		public virtual bool Equals(ShotDebugInfo other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ShotDebugInfo([System.Runtime.CompilerServices.Nullable(1)] ShotDebugInfo original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long TickIndex, out Vector3 Position, out Vector3 LookDirection, out ShotPartDebugInfo[] Parts, out HitBoxShapesData HitBoxShapesData)
		{
			TickIndex = default(long);
			Position = default(Vector3);
			LookDirection = default(Vector3);
			Parts = null;
			HitBoxShapesData = null;
		}
	}
}
