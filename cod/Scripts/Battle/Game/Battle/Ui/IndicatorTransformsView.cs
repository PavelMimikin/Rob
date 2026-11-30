using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Ui
{
	public class IndicatorTransformsView : MonoBehaviour
	{
		[SerializeField]
		private RectTransform[] _indicatorTransforms;

		[SerializeField]
		public float dispersionFactor;

		[SerializeField]
		private List<Image> _images;

		public void SetDispersion(float dispersion)
		{
		}

		public void SetColor(Color color)
		{
		}
	}
}
