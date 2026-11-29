using Game.Battle.Map;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Markers;

public class LocationEventMapMarkerView : MapMarkerView
{
	private enum IconType
	{
		CargoDeliveryTake,
		CargoDeliveryPut,
		TakeCargo,
		UnlockContainer,
		CargoDeliveryTakePreparing,
		CargoDeliveryPutPreparing,
		TakeCargoPreparing,
		UnlockContainerPreparing
	}

	private static MaterialPropertyBlock _materialPropertyBlock;

	private static readonly int _currentSpriteRectProperty;

	private static readonly int _filledAngleProperty;

	[SerializeField]
	private StateGroup _preparingState;

	[SerializeField]
	private SpriteRenderer _filledImage;

	[SerializeField]
	private StateSpriteRenderer _stateIcon;

	private bool _isPreparing;

	private bool _isFilledSpriteInit;

	[field: SerializeField]
	public SpriteRenderer[] MiniMapRenderers { get; private set; }

	[field: SerializeField]
	public SpriteRenderer[] MiniMapPreparingRenderers { get; private set; }

	public void SetPreparingState(bool isPreparing)
	{
	}

	public void UpdateTimer(float fillAmount)
	{
	}

	private void InitFilledSpriteRender()
	{
	}

	public void SetIcon(MapMarkerType markerType, bool isCargoAtPosition)
	{
	}
}
