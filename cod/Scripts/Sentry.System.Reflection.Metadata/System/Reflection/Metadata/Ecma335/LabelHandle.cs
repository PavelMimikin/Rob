using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct LabelHandle : IEquatable<LabelHandle>
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public bool IsNil
		{
			get
			{
				return false;
			}
		}

		internal LabelHandle(int id)
		{
			_003CId_003Ek__BackingField = 0;
		}

		public bool Equals(LabelHandle other)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(LabelHandle left, LabelHandle right)
		{
			return false;
		}

		public static bool operator !=(LabelHandle left, LabelHandle right)
		{
			return false;
		}
	}
}
