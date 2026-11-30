using Content.ContentWrappers;
using UnityEngine;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.Map
{
	public class MapMarkerView : MonoBehaviour, IComponentContent
	{
		[SerializeField]
		private Transform _transform;

		[SerializeField]
		private Transform _scaleTransform;

		[SerializeField]
		[EnumInfo(typeof(TurnAbility))]
		private EnumStateElement<TurnAbility> _turnAbilityState;

		[Header("Animation")]
		[SerializeField]
		private ScaleTweenAnimation _tweenAnimation;

		[SerializeField]
		private TweenAnimation _showTweenAnimation;

		private float _scale;

		private float _onBorderScale;

		private bool _onBorder;

		private float _alpha;

		[field: SerializeField]
		public SpriteRenderer MarkerRenderer { get; private set; }

		[field: SerializeField]
		public MarkerHeightIndicatorView HeightIndicatorView { get; private set; }

		public bool OnBorder
		{
			get
			{
				return false;
			}
		}

		public bool IsShown { get; private set; }

		public bool IsEnabled { get; private set; }

		private void Awake()
		{
		}

		public void SetManualRotation(bool isManualRotation)
		{
		}

		public void SetRotation(float angleY, float angleX = 90f)
		{
		}

		public void SetPosition(Vector3 position)
		{
		}

		public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
		{
		}

		public void SetScale(float scale, float onBorderScale)
		{
		}

		public void SetOnBorder(bool onBorder)
		{
		}

		public void SetSize(Vector2 size)
		{
		}

		public void SetSprite(Sprite sprite, Color color)
		{
		}

		public void SetAlpha(float alpha)
		{
		}

		public float GetAlpha()
		{
			return 0f;
		}

		public void SetEnableMarkerIcon(bool isEnabled)
		{
		}

		public void StartPulsingAnimation()
		{
		}

		public void StopPulsingAnimation()
		{
		}

		public void SetSpriteSliced()
		{
		}

		public void SetSpriteSimple()
		{
		}

		public void Show(bool needAnim)
		{
		}

		public void Hide(bool needAnim)
		{
		}

		public Vector2 GetSize()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
