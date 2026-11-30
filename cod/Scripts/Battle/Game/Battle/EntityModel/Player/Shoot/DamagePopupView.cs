using ColorTheme;
using TMPro;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Battle.EntityModel.Player.Shoot
{
	public class DamagePopupView : MonoBehaviour
	{
		[SerializeField]
		private TweenAnimation _tweenAnimation;

		[SerializeField]
		private RectTransform _textCnt;

		[SerializeField]
		private float _badFactor;

		[SerializeField]
		private float _xAnimFactorMin;

		[SerializeField]
		private float _xAnimFactorMax;

		[SerializeField]
		private float _yAnimFactorMin;

		[SerializeField]
		private float _yAnimFactorMax;

		[SerializeField]
		private TextMeshProUGUI _textLabel;

		[SerializeField]
		private float _headScaleModificator;

		[SerializeField]
		private PaletteColor _headColor;

		[SerializeField]
		private PaletteColor _armorColor;

		[SerializeField]
		private PaletteColor _immuneColor;

		private RectTransform _rectTransform;

		private bool _isVisible;

		private Color _regular;

		private Vector3 _regularScale;

		private Vector3 _headScale;

		public float Duration
		{
			get
			{
				return 0f;
			}
		}

		public float BadFactor
		{
			get
			{
				return 0f;
			}
		}

		private void Awake()
		{
		}

		public void Show(int damage, bool isHead, bool isArmor)
		{
		}

		public void ShowImmune(string text)
		{
		}

		public void SetPosition(Vector2 position)
		{
		}

		public void SetVisible(bool flag)
		{
		}

		public void SetAnimPosition(float animProgress, bool isRight, float dataAnimRndX, float dataAnimRndY)
		{
		}

		public void Reset()
		{
		}
	}
}
