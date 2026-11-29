using System;
using System.Runtime.CompilerServices;
using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Battle.Entities.Grenade.Views;
using Game.Battle.KillLogs;
using Models.References.Grenade;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Entities.Grenade;

[Serializable]
public class GrenadeViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[Header("Assets")]
	[SerializeField]
	private AssetReference _grenade;

	[SerializeField]
	private AssetReference _grenadeImpact;

	[SerializeField]
	[Tooltip("Только если установлен HasSmokeScreen")]
	private AssetReference _smokescreenVfx;

	[field: Header("Settings")]
	[field: SerializeField]
	public IdentifiedProperty<GrenadeDescription> Identified { get; private set; }

	[field: SerializeField]
	public Event ImpactEvent { get; private set; }

	[field: SerializeField]
	public Event CollisionWithSurfaceEvent { get; private set; }

	[field: SerializeField]
	public bool HasSmokescreen { get; private set; }

	[field: SerializeField]
	public bool TerminateSmokescreenVfxOnDispose { get; private set; }

	[field: SerializeField]
	public Color SmokescreenColor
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

	[field: SerializeField]
	public float SmokeExtraRange { get; private set; }

	[field: SerializeField]
	public AnimationCurve SmokeLevelByTime { get; private set; }

	[field: Header("Indicator")]
	[field: SerializeField]
	[field: Tooltip("Показываем ли индикацию гранат вообще")]
	public bool IndicatorEnabled { get; private set; }

	[field: SerializeField]
	[field: Tooltip("Иконка индикации гранат")]
	public Sprite IndicatorIcon { get; private set; }

	[field: SerializeField]
	[field: Tooltip("Дистанция, ближе которой отрисовываем индикацию")]
	public float IndicatorVisibleDistance { get; private set; }

	[field: SerializeField]
	[field: Tooltip("Дистанция, дальше которой иконка (которая в круге) будет в состоянии \"Далеко\"")]
	public float IndicatorIsFarDistance { get; private set; }

	[field: SerializeField]
	[field: Tooltip("Размер иконки (которая в поле зрения) при максимальной дистации")]
	public float IndicatorMinScale { get; private set; }

	[field: SerializeField]
	[field: Tooltip("Смещение индикации относительно центра гранаты")]
	public Vector3 IndicatorPosOffset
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

	[field: Header("Kill Logs")]
	[field: SerializeField]
	public KillLogIconSize KillLogIconSize { get; private set; }

	[field: SerializeField]
	public Sprite KillLogIcon { get; private set; }

	public PooledLoadedComponentContent<GrenadeView> Grenade { get; private set; }

	public PooledLoadedComponentContent<ParticleSystem> GrenadeImpactVfx { get; private set; }

	public PooledLoadedComponentContent<AerosolGrenadeVfxView> SmokescreenVfx { get; private set; }

	public string Id => null;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
