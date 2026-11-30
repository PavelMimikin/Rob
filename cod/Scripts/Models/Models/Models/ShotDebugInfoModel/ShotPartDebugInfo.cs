using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.Models.ShotDebugInfoModel
{
	public class ShotPartDebugInfo : IEquatable<ShotPartDebugInfo>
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

		public Vector3 From { get; set; }

		public Vector3 To { get; set; }

		public Vector3[] Hits { get; set; }

		public ShotPartDebugInfo(Vector3 From, Vector3 To, Vector3[] Hits)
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
		public static bool operator !=(ShotPartDebugInfo left, ShotPartDebugInfo right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ShotPartDebugInfo left, ShotPartDebugInfo right)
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
		public virtual bool Equals(ShotPartDebugInfo other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ShotPartDebugInfo([System.Runtime.CompilerServices.Nullable(1)] ShotPartDebugInfo original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Vector3 From, out Vector3 To, out Vector3[] Hits)
		{
			From = default(Vector3);
			To = default(Vector3);
			Hits = null;
		}
	}
}
