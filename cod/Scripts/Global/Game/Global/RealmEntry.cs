using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.Realm;

namespace Game.Global
{
	public class RealmEntry : IEquatable<RealmEntry>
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

		public string Region { get; set; }

		public int Realm { get; set; }

		public int Name1st { get; set; }

		public int Name2nd { get; set; }

		public int UserCount { get; set; }

		public long StartTs { get; set; }

		public RealmVersion Version { get; set; }

		public RealmEntry(string Region, int Realm, int Name1st, int Name2nd, int UserCount, long StartTs, RealmVersion Version)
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
		public static bool operator !=(RealmEntry left, RealmEntry right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(RealmEntry left, RealmEntry right)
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
		public virtual bool Equals(RealmEntry other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RealmEntry([System.Runtime.CompilerServices.Nullable(1)] RealmEntry original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Region, out int Realm, out int Name1st, out int Name2nd, out int UserCount, out long StartTs, out RealmVersion Version)
		{
			Region = null;
			Realm = default(int);
			Name1st = default(int);
			Name2nd = default(int);
			UserCount = default(int);
			StartTs = default(long);
			Version = default(RealmVersion);
		}
	}
}
