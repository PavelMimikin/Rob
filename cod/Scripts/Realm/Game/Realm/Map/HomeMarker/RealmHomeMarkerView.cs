using System.Collections.Generic;
using UI;
using UnityEngine;

namespace Game.Realm.Map.HomeMarker
{
	public class RealmHomeMarkerView : RealmMarkerView
	{
		[SerializeField]
		protected RectTransform _arrowTransform;

		private float _lastAngle;

		[field: SerializeField]
		public CompositeButtonView CompositeButtonView { get; private set; }

		[field: SerializeField]
		public RectTransform HomeMarkersContainer { get; private set; }

		[field: SerializeField]
		public List<RealmMemberMarkerView> HomeMarkers { get; private set; }

		[field: SerializeField]
		public RealmMarkerSelectionView SelectionView { get; private set; }

		[field: SerializeField]
		public RealmMarkerAttentionView AttentionView { get; private set; }

		public void SetHomeMarkersRotation(float angle)
		{
		}

		public void SetArrowRotation(float angle)
		{
		}
	}
}
