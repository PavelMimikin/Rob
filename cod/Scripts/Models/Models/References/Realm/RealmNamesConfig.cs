using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class RealmNamesConfig
	{
		[CompilerGenerated]
		private readonly int _003CFirstWordsMaxCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSecondWordsMaxCount_003Ek__BackingField;

		public int FirstWordsMaxCount
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstWordsMaxCount_003Ek__BackingField;
			}
		}

		public int SecondWordsMaxCount
		{
			[CompilerGenerated]
			get
			{
				return _003CSecondWordsMaxCount_003Ek__BackingField;
			}
		}

		public RealmNamesConfig(int firstWordsMaxCount, int secondWordsMaxCount)
		{
		}
	}
}
