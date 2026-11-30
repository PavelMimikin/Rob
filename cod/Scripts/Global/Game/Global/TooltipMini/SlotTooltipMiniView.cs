using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ColorTheme;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.TooltipMini
{
	public class SlotTooltipMiniView : MonoBehaviour
	{
		[Serializable]
		private class StatInfo
		{
			[SerializeField]
			public GameObject Container;

			[SerializeField]
			public LocalizeStringEvent Name;

			[SerializeField]
			public TextLabel<string> Value;
		}

		[Serializable]
		private class BuyerBonusInfo
		{
			public enum ActiveState
			{
				None = 0,
				Active = 1
			}

			[SerializeField]
			public GameObject Container;

			[SerializeField]
			public TextLabel<string> Level;

			[SerializeField]
			public TextLabel<string> Percent;

			[SerializeField]
			public StateGroup ActiveGroup;
		}

		private readonly Vector3[] _corners;

		[SerializeField]
		private TextMeshProUGUI _itemName;

		[SerializeField]
		private TextMeshProUGUI _itemNameSecond;

		[SerializeField]
		private TextMeshProUGUI _itemNameThird;

		[SerializeField]
		private TextMeshProUGUI _itemDescription;

		[SerializeField]
		private StateElementBase _itemDescriptionState;

		[SerializeField]
		private TextMeshProUGUI _secondItemDescription;

		[SerializeField]
		private StateElementBase _secondItemDescriptionState;

		[SerializeField]
		private TextMeshProUGUI _itemDescriptionLeftLine;

		[SerializeField]
		private TextMeshProUGUI _itemDescriptionRightLine;

		[SerializeField]
		private TextMeshProUGUI _itemDescriptionSecondLeftLine;

		[SerializeField]
		private TextMeshProUGUI _itemDescriptionSecondRightLine;

		[SerializeField]
		private TextMeshProUGUI _itemDescriptionThirdLeftLine;

		[SerializeField]
		private TextMeshProUGUI _itemDescriptionThirdRightLine;

		[SerializeField]
		private GameObject _leftRightDescriptionContainer;

		[SerializeField]
		private GameObject _leftRightSecondDescriptionContainer;

		[SerializeField]
		private GameObject _leftRightThirdDescriptionContainer;

		[SerializeField]
		private PaletteColor _leftRightColor;

		[Space]
		[SerializeField]
		private GameObject _statContainer;

		[SerializeField]
		private StatInfo[] _statInfo;

		[Space]
		[SerializeField]
		private RectTransform _transform;

		[SerializeField]
		private RectTransform[] _transformsForCorners;

		[Space]
		[SerializeField]
		private GameObject _buyerBonusHeader;

		[SerializeField]
		private GameObject _buyerBonusPanel;

		[SerializeField]
		private BuyerBonusInfo[] _buyerBonusInfo;

		private GameObject _gameObject;

		[field: SerializeField]
		public RectChangeListener RectChangeListener { get; private set; }

		private GameObject CachedGameObject
		{
			get
			{
				return null;
			}
		}

		public void SetActive(bool isActive)
		{
		}

		public Vector2 GetCurrentSize()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public ValueTuple<Vector2, Vector2> GetCorners()
		{
			return default(ValueTuple<Vector2, Vector2>);
		}

		public void SetPosition(Vector2 position)
		{
		}

		public void SetTitle(LocalizedString title)
		{
		}

		public void SetSecondTitle(LocalizedString title)
		{
		}

		public void SetThirdTitle(LocalizedString title)
		{
		}

		public void SetDescription(LocalizedString description, TooltipMiniContext.DescriptionState state = TooltipMiniContext.DescriptionState.Default)
		{
		}

		public void SetTwoDescriptions(LocalizedString description, LocalizedString description2, TooltipMiniContext.DescriptionState state, TooltipMiniContext.DescriptionState state2)
		{
		}

		public void SetStats([TupleElementNames(new string[] { "statName", "statValue" })] List<ValueTuple<LocalizedString, string>> data)
		{
		}

		public void SetDescription([TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })] ValueTuple<string, string, bool>[] descriptions)
		{
		}

		public void SetSecondDescription([TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })] ValueTuple<string, string, bool>[] descriptions)
		{
		}

		public void SetThirdDescription([TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })] ValueTuple<string, string, bool>[] descriptions)
		{
		}

		public void ShowBuyerBonusHeader()
		{
		}

		public void SetBuyerBonuses([TupleElementNames(new string[] { "levelValue", "percentValue", "isSelect" })] List<ValueTuple<string, string, bool>> data)
		{
		}

		private void GetLeftRightText([TupleElementNames(new string[] { "leftDescription", "rightDescription", "isEnable" })] ValueTuple<string, string, bool>[] descriptions, out string leftText, out string rightText)
		{
			leftText = null;
			rightText = null;
		}

		private void SetLeftRightDescription(string leftDescriptions, string rightDescriptions)
		{
		}

		private void SetSecondLeftRightDescription(string leftDescriptions, string rightDescriptions)
		{
		}

		private void SetThirdLeftRightDescription(string leftDescriptions, string rightDescriptions)
		{
		}

		public void Clear()
		{
		}
	}
}
