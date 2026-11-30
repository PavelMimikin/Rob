using Framework.Replication.EnumItem;
using Models.References.ShopPack;

namespace Models.Models.ShopPacks
{
	public static class ShopPackRules
	{
		public static bool IsPackSkin(IEnumItem skin)
		{
			return false;
		}

		public static bool ContainsSkin(ShopPackDescription pack, IEnumItem skin)
		{
			return false;
		}

		public static int CalculateCompensation(ShopPackDescription pack, ShopPackOwnershipModel ownership)
		{
			return 0;
		}

		public static bool HasAnythingToGrant(ShopPackDescription pack, ShopPackOwnershipModel ownership)
		{
			return false;
		}

		public static bool CanGrant(ShopPackDescription pack, ShopPackOwnershipModel ownership)
		{
			return false;
		}

		public static bool IsAvailableOutsideRotation(ShopPackDescription pack, long now)
		{
			return false;
		}

		public static int GetPrice(ShopPackDescription pack, bool isFeatured, int featuredPrice)
		{
			return 0;
		}
	}
}
