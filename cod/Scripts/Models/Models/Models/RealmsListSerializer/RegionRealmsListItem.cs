using Models.Models.Realm;

namespace Models.Models.RealmsListSerializer
{
	public struct RegionRealmsListItem
	{
		public int Id;

		public int NameFirstWordIndex;

		public int NameSecondWordIndex;

		public int UsersCount;

		public long StartTs;

		public RealmVersion Version;
	}
}
