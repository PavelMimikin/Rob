using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Game.Battle.EntityModel.BreakableColliderSet;
using Models.References.Door;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle
{
	public class DoorViewDescriptions : ViewDescriptions<DoorDescription, DoorViewDescription>
	{
		[SerializeField]
		private AssetReference _animatedGlass;

		[SerializeField]
		private AssetReference _animatedGlassFrame;

		[field: SerializeField]
		public Switch KinematicDoorWwiseSwitch { get; private set; }

		public PooledLoadedComponentContent<CompositeBreakableAnimationView> AnimatedGlass { get; private set; }

		public PooledLoadedComponentContent<CompositeBreakableAnimationView> AnimatedGlassFrame { get; private set; }

		[field: SerializeField]
		public int AnimatedGlassTime { get; private set; }

		protected override void AfterDeserialize()
		{
		}
	}
}
