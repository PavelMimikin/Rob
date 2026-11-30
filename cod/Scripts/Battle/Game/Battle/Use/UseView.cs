using System;
using System.Collections.Generic;
using Game.Global.Rare;
using Models.References.Inventory;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.SmartFormat.PersistentVariables;
using Utils.UiState;

namespace Game.Battle.Use
{
	public abstract class UseView : MonoBehaviour
	{
		private const int _enable = 1;

		private const int _disable = 0;

		[SerializeField]
		private StateElementBase _targetState;

		[Header("Name")]
		[SerializeField]
		private LocalizeStringEvent _header;

		[SerializeField]
		private TextMeshProUGUI _headerTmp;

		[SerializeField]
		private LocalizedString _nameWithTag;

		[SerializeField]
		private LocalizedString _parameterizedName;

		[SerializeField]
		private StateGroup _nameGroup;

		[SerializeField]
		private RareView _titleRareView;

		[SerializeField]
		private RareView _titleBackgroundRareView;

		[Header("Notification")]
		[SerializeField]
		private StateGroup _notificationStateGroup;

		[SerializeField]
		private LocalizeStringEvent _notificationText;

		[SerializeField]
		private HighlightAnimationView _useHighlighter;

		[NonSerialized]
		protected int _count;

		private StringVariable _clanTag;

		private StringVariable _nickname;

		private RectTransform _highlighterTransform;

		private int? _lastPointerIndex;

		[field: Header("Hint")]
		[field: SerializeField]
		public List<UseHintView> UseHintViews { get; private set; }

		public void ShowByTarget(bool show)
		{
		}

		public void SetRarity(RarityItem rarity)
		{
		}

		public void EnableTargetName(LocalizedString localizedString)
		{
		}

		public void EnableTargetName(string nickname, string clanTag)
		{
		}

		public void EnableTargetName(IVariable firstVariable, IVariable secondVariable)
		{
		}

		public void DisableTargetName()
		{
		}

		public void SetNotificationState(NotificationUseState state)
		{
		}

		public void SetNotificationText(LocalizedString text)
		{
		}

		public void ShowHints(int count)
		{
		}

		public void ShowPointer(int index)
		{
		}

		public void HidePointer()
		{
		}

		protected abstract void OnHintsCountChanged();
	}
}
