using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Ui
{
	public class VignetteBloodView : MonoBehaviour
	{
		[SerializeField]
		private BloodParam[] bloodParam;

		[SerializeField]
		private Image blood1;

		[SerializeField]
		private Image blood2;

		private int _bloodIndex;

		private void Awake()
		{
		}

		public void SetHp(float hp)
		{
		}

		public void Update()
		{
		}

		public void SetInstantAnim()
		{
		}
	}
}
