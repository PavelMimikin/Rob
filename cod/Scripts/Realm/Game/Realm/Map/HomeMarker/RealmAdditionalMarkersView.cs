using System.Collections.Generic;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Realm.Map.HomeMarker
{
	public class RealmAdditionalMarkersView : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _rectTransform;

		[SerializeField]
		private RectTransform _markersContainer;

		[SerializeField]
		[TooltipIcon("Скейл контейнера при максимальном приближении", null)]
		private float _closeScale;

		[SerializeField]
		[TooltipIcon("Скейл контейнера при максимальном отдалении", null)]
		private float _farScale;

		private float _lastZoom;

		[field: SerializeField]
		public GameObject TaxMarkerContainer { get; private set; }

		[field: SerializeField]
		public GameObject MembersContainer { get; private set; }

		[field: SerializeField]
		public List<RealmMemberMarkerView> MemberMarkers { get; private set; }

		[field: Space]
		[field: SerializeField]
		public GameObject SmallSpacer { get; private set; }

		[field: SerializeField]
		public GameObject BigSpacer { get; private set; }

		public void SetZoom(float value)
		{
		}

		public void SetPosition(Vector2 position)
		{
		}
	}
}
