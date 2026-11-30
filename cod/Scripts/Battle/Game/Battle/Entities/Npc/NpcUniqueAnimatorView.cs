using UnityEngine;

namespace Game.Battle.Entities.Npc
{
	public class NpcUniqueAnimatorView : MonoBehaviour
	{
		private readonly int _seriesIndex;

		private readonly int _action;

		[SerializeField]
		public float SeriesDurationTimer;

		[SerializeField]
		public float ShootActionTimer;

		[SerializeField]
		public int SeriesCount;

		[SerializeField]
		private Animator _animator;

		private float _resetSeriesTime;

		private float _shootActionTime;

		public void SetSeries(int seriesIndex)
		{
		}

		public void PlayAction()
		{
		}
	}
}
