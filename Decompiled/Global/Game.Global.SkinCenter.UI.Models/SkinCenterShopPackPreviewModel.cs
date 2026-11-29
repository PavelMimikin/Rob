using System.Collections.Generic;
using Framework.Core.Identified;
using Framework.Replication.EnumItem;
using Game.Global.UI.SkinCenter;
using Models.References.Achievement;
using Models.References.Character.Customizer;

namespace Game.Global.SkinCenter.UI.Models;

public class SkinCenterShopPackPreviewModel : ITemporaryIdentified, IIdentified
{
	private readonly struct ItemData(SkinCenterTab itemTab, ITemporaryIdentified ownershipModel)
	{
		public readonly SkinCenterTab ItemTab = null;

		public readonly ITemporaryIdentified OwnershipModel = null;
	}

	private readonly Dictionary<string, ItemData> _items;

	private readonly Dictionary<CharacterTabDescription, string> _wornItems;

	private readonly Dictionary<string, CharacterTabDescription> _oppositeSexItems;

	private string _id;

	public string Id
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string RequestedId { get; set; }

	public string OriginalId => null;

	public string LastCanApplyId { get; set; }

	public bool HasChanges => false;

	public CharacterSexDescription Sex { get; set; }

	public bool IsTimerOver { get; set; }

	public bool IsPackOwned { get; set; }

	public bool IsRevealShineRequested { get; set; }

	public int RevealShineIndex { get; set; }

	public float RevealShineProgress { get; set; }

	public SkinCenterTab SelectedItemTab => null;

	public bool CanSwitchSex => false;

	public bool CanSwitchWeapon => false;

	public void Clear()
	{
	}

	public void ClearWornItems()
	{
	}

	public void ResetRevealShine()
	{
	}

	public void Add(SkinCenterTab itemTab, string id, ITemporaryIdentified ownershipModel)
	{
	}

	public void AddOppositeSexWornItem(CharacterTabDescription characterTab, string id)
	{
	}

	public bool TryGetWornItemId(CharacterTabDescription characterTab, out string id)
	{
		id = null;
		return false;
	}

	public void AddCryptoCoins(string id, int cryptoCoins)
	{
	}

	public void AddInventoryItem(string id)
	{
	}

	public bool Contains(string id)
	{
		return false;
	}

	public void SwitchSex()
	{
	}

	public void SwitchWeapon(int offset)
	{
	}

	public int GetCryptoPriceToBuy()
	{
		return 0;
	}

	public bool IsOwned(string id)
	{
		return false;
	}

	public bool TryGetItem(string id, out IEnumItem item)
	{
		item = null;
		return false;
	}

	public (int, int) GetParts(string id)
	{
		return default;
	}

	public int GetImprisonmentYearsRequired(string id)
	{
		return 0;
	}

	public bool TryGetAchievementRequired(string id, out AchievementDescription achievementDescription)
	{
		achievementDescription = null;
		return false;
	}

	public void ClearNewlyUnlockedFor(string id)
	{
	}

	public int GetNewlyUnlockedCountFor(string id)
	{
		return 0;
	}

	public int GetNewlyUnlockedCount()
	{
		return 0;
	}
}
