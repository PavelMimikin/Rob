using Game.Battle.Entities.Player.Updaters;
using UnityEngine;
using UnityEngine.UI;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.Ui
{
	public class AimPointerView : MonoBehaviour
	{
		private const float _eps = 0.0001f;

		[SerializeField]
		private CanvasGroup _indicatorCanvas;

		[SerializeField]
		private StateGroup _impactBodyPartStateGroup;

		[SerializeField]
		private RectTransform _impactIndicatorTransform;

		[SerializeField]
		private StateGroup _armorStateGroup;

		[SerializeField]
		private AimImpactTween aimImpactTweenTransform;

		[SerializeField]
		private AlphaCanvasGroupTweenAnimation impactTweenAlpha;

		[SerializeField]
		private GameObject _point;

		[SerializeField]
		private AimPointerImpactJitterView _impactJitter;

		[SerializeField]
		private TweenGroup _killAnimation;

		[SerializeField]
		private float _minRotationOffset;

		[SerializeField]
		private float _maxRotationOffset;

		[SerializeField]
		private float _minScaleMultiplier;

		[SerializeField]
		private float _maxScaleMultiplier;

		[SerializeField]
		private Image _pointImage;

		[SerializeField]
		private float _shotPointKickMultiplier;

		[SerializeField]
		private float _shotPointReturnDuration;

		[SerializeField]
		private AimTargetColorViewDescription _aimTargetColorViewDescription;

		[SerializeField]
		public float dispersionZeroPivotImpact;

		[SerializeField]
		public float dispersionFactorImpact;

		[SerializeField]
		public IndicatorTransformsView[] indicatorTransformsViews;

		[SerializeField]
		private StateGroup _stateGroupAimType;

		private bool _isArmorAnimPlay;

		private bool _isArmorVisible;

		private RectTransform _pointTransform;

		private Vector2 _pointOriginalAnchoredPosition;

		private Vector2 _shotPointKickOffset;

		private Vector2 _shotPointKickVelocity;

		[field: SerializeField]
		public float ArmorVisibleTime { get; private set; }

		[field: SerializeField]
		public AimPointerIconView IconView { get; private set; }

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		public void Hit(bool isHead, bool isArmor, float spread)
		{
		}

		public void SetVisible(bool isVisiblePoint, bool isVisibleIndicator)
		{
		}

		public void SetIndicatorsColor(int aimIndex, AimTargetModel.DangerousLevel dangerousLevel)
		{
		}

		public void SetPointColor(AimTargetModel.DangerousLevel dangerousLevel)
		{
		}

		public void SetDispersion(int aimIndex, float dispersion)
		{
		}

		public void HitPoint(float shotSpreadOffsetX, float shotSpreadOffsetY)
		{
		}

		public void SwitchAimType(int aimIndex)
		{
		}

		public void PlayKillAnim()
		{
		}

		public void StopKillAnim()
		{
		}

		public void UpdateShotPointKick()
		{
		}

		private void ApplyShotPointOffset(Vector2 offset)
		{
		}

		private void ResetShotPointKick()
		{
		}
	}
}
