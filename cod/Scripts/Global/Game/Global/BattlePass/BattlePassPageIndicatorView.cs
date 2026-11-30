using Game.Global.UI;
using Kefir.InspectorAttributes;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.BattlePass
{
	public class BattlePassPageIndicatorView : MonoBehaviour
	{
		[SerializeField]
		[TooltipIcon("Длина полоски: доля высоты колонки индикаторов", null)]
		private LayoutElement _layoutElement;

		[SerializeField]
		[TooltipIcon("Доля длины полоски текущей страницы в середине", null)]
		private float _currentLength;

		[SerializeField]
		[TooltipIcon("Доля длины полоски текущей страницы, если она первая или последняя", null)]
		private float _currentEdgeLength;

		[SerializeField]
		[TooltipIcon("Доля длины полоски остальных страниц", null)]
		private float _otherLength;

		[field: SerializeField]
		[field: TooltipIcon("Клик по полоске переводит скролл на её страницу, текущая выделена аниматором", null)]
		public ChosenCompositeButtonView Button { get; private set; }

		public void SetCurrent(bool isCurrent, bool isEdge)
		{
		}
	}
}
