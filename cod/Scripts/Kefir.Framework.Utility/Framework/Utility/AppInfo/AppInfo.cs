using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Utility.AppInfo
{
	[NullableContext(1)]
	[Nullable(0)]
	public class AppInfo : IEquatable<AppInfo>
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

		public string Name { get; set; }

		public int Process { get; set; }

		public string Version { get; set; }

		public string Environment { get; set; }

		public AppInfo(string Name, int Process, string Version, string Environment)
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

		[NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(AppInfo left, AppInfo right)
		{
			return false;
		}

		[NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(AppInfo left, AppInfo right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(AppInfo other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AppInfo(AppInfo original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Name, out int Process, out string Version, out string Environment)
		{
			Name = null;
			Process = default(int);
			Version = null;
			Environment = null;
		}
	}
}
