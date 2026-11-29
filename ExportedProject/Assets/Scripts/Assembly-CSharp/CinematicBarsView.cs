using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class CinematicBarsView : MonoBehaviour
{
	[SerializeField]
	private RectTransform _top;

	[SerializeField]
	private RectTransform _bottom;

	[Tooltip("Соотношение сторон кадра без полос. 2.28 даёт ~11% сверху и снизу на 16:9, 2.39 — классический скоуп.")]
	[SerializeField]
	private float _targetAspect;

	[Tooltip("Максимальная высота одной полосы в долях экрана — чтобы на 4:3 и уже не съедало кадр.")]
	[Range(0f, 0.5f)]
	[SerializeField]
	private float _maxBar;

	[Tooltip("Множитель высоты, можно анимировать в таймлайне (выезд/уезд полос).")]
	[Range(0f, 1f)]
	[SerializeField]
	private float _amount;

	[Header("Авто-выезд по таймлайну (необязательно)")]
	[SerializeField]
	private PlayableDirector _director;

	[Tooltip("Та же камера, что ExitCamera у LocationIntroCinematicView. HUD появляется на середине её клипа — к этому моменту полосы уже уходят. Без камеры — к концу таймлайна.")]
	[SerializeField]
	private CinemachineVirtualCamera _exitCamera;

	[SerializeField]
	private float _fadeIn;

	[Tooltip("Длительность ухода полос, сек. Уход заканчивается в момент появления HUD.")]
	[SerializeField]
	private float _fadeOut;

	[Tooltip("Сглаживание высоты в игре, сек. Гасит скачки в один кадр (сброс таймлайна, рывок времени после загрузки) и даёт мягкий выезд.")]
	[SerializeField]
	private float _smoothTime;

	private const DrivenTransformProperties DrivenProperties = DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition | DrivenTransformProperties.SizeDelta;

	private RectTransform _rect;

	private DrivenRectTransformTracker _tracker;

	private float _appliedHeight;

	private float _height;

	private float _heightVelocity;

	private bool _isFadingOut;

	private double? _hideTime;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void LateUpdate()
	{
	}

	private void OnRectTransformDimensionsChange()
	{
	}

	private void Refresh(bool advance)
	{
	}

	private float DirectorEnvelope()
	{
		return 0f;
	}

	private double GetHideTime()
	{
		return 0.0;
	}

	private double? FindExitCameraHudTime()
	{
		return null;
	}

	private static void SetBar(RectTransform bar, float minY, float maxY)
	{
	}
}
