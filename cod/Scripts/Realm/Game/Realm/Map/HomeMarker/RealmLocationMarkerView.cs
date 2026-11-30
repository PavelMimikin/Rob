using UI;
using UnityEngine;

namespace Game.Realm.Map.HomeMarker
{
	public class RealmLocationMarkerView : RealmMarkerView
	{
		[field: SerializeField]
		public CompositeButtonView CompositeButtonView { get; private set; }

		[field: SerializeField]
		public ImageView LocationIcon { get; private set; }

		[field: SerializeField]
		public RealmMarkerSelectionView SelectionView { get; private set; }

		[field: SerializeField]
		public RealmMarkerAttentionView AttentionView { get; private set; }
	}
}
