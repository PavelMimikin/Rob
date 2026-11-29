using System.Runtime.CompilerServices;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Realm.Map.Camera;

[CreateAssetMenu(fileName = "MapCameraSettingsViewDescription", menuName = "ScriptableObjects/ViewDescription/MapCameraSettingsViewDescription", order = 0)]
public class MapCameraSettingsViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[field: Space]
	[field: TooltipIcon("Минимальная дистанция камеры (максимальное приближение)", null)]
	[field: SerializeField]
	public float MinDistance { get; private set; }

	[field: TooltipIcon("Максимальная дистанция камеры (максимальное отдаление)", null)]
	[field: SerializeField]
	public float MaxDistance { get; private set; }

	[field: TooltipIcon("Дистанция, на которой видна дополнительная информация", null)]
	[field: SerializeField]
	public float DetailDistance { get; private set; }

	[field: Space]
	[field: TooltipIcon("Инерция при перетаскивании камеры", null)]
	[field: SerializeField]
	public float DragInertia { get; private set; }

	[field: TooltipIcon("Скорость приближения/отдаления", null)]
	[field: SerializeField]
	public float ZoomSpeed { get; private set; }

	[field: TooltipIcon("Скорость сглаживания приближения/отдаления", null)]
	[field: SerializeField]
	public float ZoomLerpSpeed { get; private set; }

	[field: Space]
	[field: TooltipIcon("Центр границ перемещения камеры. Удобнее менять в RealmGridLevelEditor", null)]
	[field: SerializeField]
	public Vector2 BordersCenter
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: TooltipIcon("Размер границ перемещения камеры. Удобнее менять в RealmGridLevelEditor", null)]
	[field: SerializeField]
	public Vector2 BordersSize
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: TooltipIcon("Эффект 'резинки' у границ перемещения", null)]
	[field: SerializeField]
	public float BorderRubberbandDrag { get; private set; }

	[field: Space]
	[field: TooltipIcon("Начальная дистанция камеры", null)]
	[field: SerializeField]
	public float StartDistance { get; private set; }

	[field: TooltipIcon("Начальная позиция камеры", null)]
	[field: SerializeField]
	public Vector3 LookPositionStart
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: Header("Location")]
	[field: TooltipIcon("Скорость движения камеры к локации (+ поселению)", null)]
	[field: SerializeField]
	public float LocationSpeed { get; private set; }

	[field: Header("Sector")]
	[field: TooltipIcon("Дистанция приближения камеры при клике на сектор", null)]
	[field: SerializeField]
	public float SectorDistance { get; private set; }

	[field: TooltipIcon("Скорость движения камеры при клике на сектор", null)]
	[field: SerializeField]
	public float SectorSpeed { get; private set; }

	[field: TooltipIcon("Скорость приближения при клике на сектор", null)]
	[field: SerializeField]
	public float SectorZoomSpeed { get; private set; }

	public Vector2 BordersMin
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector2 BordersMax
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool IsDetailDistance(float distance)
	{
		return false;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	public float GetNormalizedZoomByDistance(float distanceValue)
	{
		return 0f;
	}

	public float GetNormalizedDistance(float distanceValue)
	{
		return 0f;
	}

	public float GetDistanceByNormalizedValue(float normalizedValue)
	{
		return 0f;
	}

	public Vector3 ClampByBorders(Vector3 value)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public float ClampByDistance(float value)
	{
		return 0f;
	}
}
