using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;

namespace Game.Global.PlayerPrefsFile
{
	public class RevealContainerPrefsData : CompositeData
	{
		public const int PermanentCapacity = 8;

		public const int TemporaryCapacity = 64;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CRevealId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, IPrimitiveData<string>> _003CSnapshot_003Ek__BackingField;

		public static int MaxLenght
		{
			get
			{
				return 0;
			}
		}

		public IPrimitiveData<long> RevealId
		{
			[CompilerGenerated]
			get
			{
				return _003CRevealId_003Ek__BackingField;
			}
		}

		public DictionaryData<int, IPrimitiveData<string>> Snapshot
		{
			[CompilerGenerated]
			get
			{
				return _003CSnapshot_003Ek__BackingField;
			}
		}
	}
}
