using Content.ContentWrappers;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Map
{
	public class MarkerHeightIndicatorView : MonoBehaviour, IComponentContent
	{
		private const float _heightIndicatorOffset = 0.125f;

		[SerializeField]
		[EnumInfo(typeof(HeightDifference))]
		private EnumStateElement<HeightDifference> _heightDifferenceState;

		private float _higherPositionY;

		private float _lowerPositionY;

		private HeightDifference _currentHeight;

		[field: SerializeField]
		public SpriteRenderer Renderer { get; private set; }

		public void RecalculateRelativePositions(SpriteRenderer markerRenderer)
		{
		}

		public void SetHeightDifferenceState(HeightDifference diff)
		{
		}

		public void ResetOnDisposeContent()
		{
		}
	}
}
