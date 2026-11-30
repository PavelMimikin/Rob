using System.Collections.Generic;
using Game.Global.UI.Quests;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Map
{
	public class MapObjectivesPanelView : MonoBehaviour
	{
		public enum ObjectivesPanelVisibility
		{
			Collapsed = 0,
			Shown = 1
		}

		[field: SerializeField]
		[field: EnumInfo(typeof(ObjectivesPanelVisibility))]
		public EnumStateElement<ObjectivesPanelVisibility> PanelState { get; private set; }

		[field: SerializeField]
		public List<MapCollectionPanelView> CollectionPanels { get; private set; }

		[field: SerializeField]
		public QuestTutorialView QuestTutorial { get; private set; }

		[field: SerializeField]
		public MapEventPanelView EventPanel { get; private set; }
	}
}
