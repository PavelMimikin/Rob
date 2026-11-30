using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core;
using Core.Updater;
using UnityEngine;
using Utils.Wires;

namespace Game.Battle.LocationEffects
{
	public class BattleLocationWiresAnimationUpdater : IUpdater
	{
		private readonly List<WireAnimationController> _animations;

		public BattleLocationWiresAnimationUpdater([TupleElementNames(new string[] { "material", "settings" })] Dictionary<ValueTuple<Material, WireAnimationSettings>, List<MeshRenderer>> wires, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
