using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	internal struct CommandItemInfo
	{
		[CompilerGenerated]
		private readonly int _003CIndex_003Ek__BackingField;

		public string Name
		{
			[IsReadOnly]
			get;
			set; }

		public int Index
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CIndex_003Ek__BackingField;
			}
		}

		public CommandItemInfo(int index, string name)
		{
			Name = null;
			_003CIndex_003Ek__BackingField = 0;
		}

		public override string ToString()
		{
			return null;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override bool Equals(object obj)
		{
			return false;
		}
	}
}
