using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Ui
{
	public class VignetteView : MonoBehaviour
	{
		[SerializeField]
		private Image _image;

		[SerializeField]
		private float _fadeOutSpeed;

		private float _alpha;

		public float FadeOutSpeed
		{
			get
			{
				return 0f;
			}
		}

		public float Alpha
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}
	}
}
