using System.Collections.Generic;
using Core;
using Core.Updater;
using UnityEngine;
using Utils.Wires;

namespace Game.Battle.LocationEffects;

public class BattleLocationWiresAnimationUpdater : IUpdater
{
	private readonly List<WireAnimationController> _animations;

	public BattleLocationWiresAnimationUpdater(Dictionary<(Material material, WireAnimationSettings settings), List<MeshRenderer>> wires, IRegisterDisposable registerDisposable)
	{
	}

	public void Update()
	{
	}
}
