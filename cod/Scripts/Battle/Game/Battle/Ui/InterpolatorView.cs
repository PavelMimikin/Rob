using UI;
using UnityEngine;

namespace Game.Battle.Ui
{
	public class InterpolatorView : MonoBehaviour
	{
		[SerializeField]
		private SlicedFilledImage _progress;

		[Tooltip("Время в ms, за которое заполнится весь прогресс")]
		[SerializeField]
		private float _duration;

		private float _to;

		private bool IsUpdate
		{
			get
			{
				return false;
			}
		}

		public void SetProgress(float to, bool isForce = false)
		{
		}

		private void Update()
		{
		}
	}
}
