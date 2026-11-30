using System;
using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global
{
	public class RealmEntryView : MonoBehaviour
	{
		[SerializeField]
		[EnumInfo(typeof(LineOccupancy))]
		public EnumStateElement<LineOccupancy> _lineOccupancyState;

		[SerializeField]
		[EnumInfo(typeof(RealmOccupancy))]
		private EnumStateElement<RealmOccupancy> _realmOccupancyState;

		[field: SerializeField]
		public TextLabel<string, int> RealmIdLabel { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI RealmNameLabel { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(RealmEntrySelection))]
		public EnumStateElement<RealmEntrySelection> RealmSelectionState { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(RealmRecommendation))]
		public EnumStateElement<RealmRecommendation> RealmRecommendationState { get; private set; }

		[field: SerializeField]
		public TextLabel<bool, bool, TimeSpan> RealmAgeLabel { get; private set; }

		[field: SerializeField]
		public TextLabel<int> RealmSizeLabel { get; private set; }

		[field: SerializeField]
		public RectTransform OldRealmTooltipContainer { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Button { get; private set; }

		[field: SerializeField]
		public CompositeButtonView TooltipButton { get; private set; }

		[field: SerializeField]
		public SwitchRealmFriendsView Friends { get; private set; }

		public void SetOccupancyState(RealmOccupancy occupancy)
		{
		}
	}
}
