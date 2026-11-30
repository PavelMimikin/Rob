using Game.Battle.Ui;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Battle.Fines
{
	public class FinesView : MonoBehaviour
	{
		[field: SerializeField]
		public GameObject Icon { get; private set; }

		[field: SerializeField]
		public InterpolatorView InterpolatorView { get; private set; }

		[field: SerializeField]
		public TweenAnimation TweenAnimation { get; private set; }
	}
}
