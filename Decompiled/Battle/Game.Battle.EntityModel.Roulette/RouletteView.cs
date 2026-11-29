using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Models.References.Roulette;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.EntityModel.Roulette;

public class RouletteView : MonoBehaviour
{
	public enum Phase
	{
		None,
		Opening,
		BetsPhase,
		RollingPhase,
		DollyPhase,
		RewardPhase
	}

	private readonly Dictionary<string, RouletteBetView> _betViewsByIds;

	private readonly Dictionary<Collider, RouletteBetView> _betViewsByColliders;

	private bool _initialized;

	[field: SerializeField]
	public TargetObjectView TargetObjectView { get; set; }

	[field: SerializeField]
	public Transform MarkerRoot { get; private set; }

	[field: SerializeField]
	public List<RouletteBetView> Bets { get; private set; }

	[field: SerializeField]
	public List<GameObject> Fields { get; private set; }

	[field: SerializeField]
	public RouletteWheelView WheelView { get; private set; }

	[field: SerializeField]
	public EnumStateElement<Phase> PhaseState { get; private set; }

	public Vector3 Position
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

	public bool TryGetBetView(RouletteBetDescription description, out RouletteBetView view)
	{
		view = null;
		return false;
	}

	public bool TryGetBetView(Collider collider, out RouletteBetView view)
	{
		view = null;
		return false;
	}

	public Vector3 GetBetPosition(RouletteBetDescription description)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private void TryInitialize()
	{
	}

	public void PostEvent(string eventKey)
	{
	}
}
