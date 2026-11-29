using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Location;
using Models.RegularGrid;
using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance;

public class BattleAssistanceModel
{
	public readonly List<int> AvailableIndexes;

	public readonly Dictionary<int, BattleAssistanceTargetModel> BattleAssistanceTargets;

	public readonly Dictionary<int, AimAssistTargetModel> AimAssistTargets;

	public readonly Dictionary<int, AutoFireTargetModel> AutoFireTargets;

	public readonly Dictionary<int, Collider> Colliders;

	private readonly HashSet<int> _dynamicIndexes;

	private readonly IRegularGrid _regularGrid;

	public bool IsActive { get; set; }

	public float MinDistance { get; set; }

	public float MaxDistance { get; set; }

	public BattleAssistanceWeaponViewDescription AssistanceWeaponViewDescription { get; set; }

	public Vector3 RaycastOrigin
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public int AvailableIndexesHash { get; private set; }

	public BattleAssistanceModel(LocationDescription locationDescription, BattleAssistanceViewDescription battleAssistanceViewDescription)
	{
	}

	public void AddStaticTarget(BattleAssistanceTargetView battleAssistanceView)
	{
	}

	public void AddDynamicTarget(BattleAssistanceTargetView battleAssistanceView)
	{
	}

	private void Add(BattleAssistanceTargetView battleAssistanceView, bool isDynamic)
	{
	}

	public void Remove(BattleAssistanceTargetView battleAssistanceView)
	{
	}

	public bool ContainsTarget(Collider collider)
	{
		return false;
	}

	public void UpdateAvailableIndexes(Vector3 playerPosition, float distance)
	{
	}
}
