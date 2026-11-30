using Game.Battle.Map.MapObjectInfoPanelViews;
using Game.Global.UI.Map;
using UI;
using UnityEngine;

namespace Game.Battle.Map
{
	public abstract class MapDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public MapView MapView { get; private set; }

		[field: SerializeField]
		public PointerButtonView PointerButtonView { get; private set; }

		[field: SerializeField]
		public RectTransform PlayerAnimation { get; private set; }

		[field: SerializeField]
		public RectTransform CameraContainer { get; private set; }

		[field: Space]
		[field: SerializeField]
		public MapTitlePanelView MapTitlePanelView { get; private set; }

		[field: SerializeField]
		public CompositeButtonView ToggleObjectivesPanelVisibilityButton { get; private set; }

		[field: SerializeField]
		public MapObjectivesPanelView MapObjectivesPanelView { get; private set; }

		[field: SerializeField]
		public MapObjectInfoPanelView MapObjectInfoPanelView { get; private set; }

		[field: SerializeField]
		public MapCounterPopulationView CounterPopulation { get; private set; }

		[field: SerializeField]
		public RectTransform[] ScaleContentObjects { get; private set; }

		[field: Space]
		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView ComplainButton { get; private set; }
	}
}
