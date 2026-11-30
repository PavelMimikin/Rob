using Framework.Replication.Data.Set;
using Framework.Replication.EnumItem;

namespace Game.Global.PlayerPrefsFile
{
	public class UnlockedSkinsCategoryPrefsModel<T> where T : EnumItem
	{
		private readonly SetData<T> _data;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public UnlockedSkinsCategoryPrefsModel(SetData<T> data)
		{
		}

		public void SetUnlocked(T skin)
		{
		}

		public void UnsetUnlocked(T skin)
		{
		}

		public bool Contains(T skin)
		{
			return false;
		}
	}
}
