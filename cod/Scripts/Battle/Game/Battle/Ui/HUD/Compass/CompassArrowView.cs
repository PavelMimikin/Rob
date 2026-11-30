using UnityEngine;

namespace Game.Battle.Ui.HUD.Compass
{
	public class CompassArrowView : MonoBehaviour
	{
		[SerializeField]
		private GameObject _firstArrow;

		[SerializeField]
		private GameObject _secondArrow;

		private int _count;

		public void SetCount(int count)
		{
		}
	}
}
