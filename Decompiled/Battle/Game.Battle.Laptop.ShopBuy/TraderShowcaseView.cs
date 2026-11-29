using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Inventory.Progress;
using Game.Battle.Inventory.Slot;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace Game.Battle.Laptop.ShopBuy;

public class TraderShowcaseView : MonoBehaviour
{
	[SerializeField]
	private float _cardSpacing;

	[SerializeField]
	private float _tierHeaderHeight;

	[SerializeField]
	private float _tierHeaderToCardSpacing;

	[SerializeField]
	private float _cardToTierHeaderSpacing;

	[SerializeField]
	private GameObject _tierHeadersParent;

	[field: SerializeField]
	public ScrollRect ScrollRect { get; private set; }

	[field: SerializeField]
	public RectTransform ScrollToSlotViewport { get; private set; }

	[field: SerializeField]
	public RectTransform AreaTransform { get; private set; }

	[field: SerializeField]
	public Transform ItemParent { get; private set; }

	[field: SerializeField]
	public InventoryProgressView InventoryProgressView { get; private set; }

	[field: SerializeField]
	public List<TraderCategoryHeaderView> TierHeaderViews { get; private set; }

	[field: SerializeField]
	public int CardsPerLine { get; private set; }

	[field: SerializeField]
	public Vector2 CardSize
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public void SetTierHeadersActive(bool active)
	{
	}

	public void ActivateNextTierHeader(int groupIndex, int startLine, LocalizedString title, bool locked)
	{
	}

	public void SetContentLines(int linesCount, int groupsCount)
	{
	}

	public void ResetScroll()
	{
	}

	public int GetLinesCount(int cardsCount)
	{
		return 0;
	}

	public Vector2 GetCardPosition(int slotIndex, int groupIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private float GetRowStep()
	{
		return 0f;
	}

	private float GetTierOffset(int groupIndex)
	{
		return 0f;
	}
}
