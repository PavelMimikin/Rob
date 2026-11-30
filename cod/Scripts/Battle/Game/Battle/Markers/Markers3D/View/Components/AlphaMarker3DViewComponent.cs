using System.Collections.Generic;
using Game.Battle.Markers.Views;
using TMPro;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.View.Components
{
	public class AlphaMarker3DViewComponent : MarkerAlphaView
	{
		[SerializeField]
		private List<SpriteRenderer> _renderers;

		[SerializeField]
		private List<TMP_Text> _texts;

		[SerializeField]
		private List<CanvasGroup> _canvasGroups;

		private List<float> _initialRenderersAlphas;

		private List<float> _initialTextsAlphas;

		private List<float> _initialCanvasAlphas;

		private void Awake()
		{
		}

		public override void SetAlpha(float value)
		{
		}
	}
}
