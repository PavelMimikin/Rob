using Models.Data;
using Models.References.Battle;

namespace Models.Models.GrenadeOwner
{
	public class GrenadeOwnerModel
	{
		private readonly PublicIdData _ownerPublicId;

		public long OwnerPublicId
		{
			get
			{
				return 0L;
			}
		}

		public string OwnerName { get; private set; }

		public string OwnerClanTag { get; private set; }

		public PlayerRoleDescription OwnerRole { get; private set; }

		public bool IsHaveOwner { get; private set; }

		public GrenadeOwnerModel(PublicIdData ownerPublicId)
		{
		}

		public void Set(long ownerPublicId, string ownerName, string ownerClanTag, PlayerRoleDescription ownerRole)
		{
		}

		public void Clear()
		{
		}
	}
}
