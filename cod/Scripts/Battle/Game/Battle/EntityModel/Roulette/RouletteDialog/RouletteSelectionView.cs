using UI;
using UnityEngine;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class RouletteSelectionView : MonoBehaviour
	{
		private bool? _selected;

		[field: SerializeField]
		public CompositeButtonView Button { get; private set; }

		[field: SerializeField]
		private Animator ButtonAnimation { get; set; }

		public void SetSelected(bool value)
		{
		}

		private void OnEnable()
		{
		}
	}
}
