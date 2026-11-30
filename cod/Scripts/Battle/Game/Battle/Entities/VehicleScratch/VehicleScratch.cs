using Content.Disposable;
using UnityEngine;

namespace Game.Battle.Entities.VehicleScratch
{
	public struct VehicleScratch
	{
		public Vector3 ScratchPosition;

		public Vector3 ScratchLocalPosition;

		public Vector3 ScratchNormal;

		public byte SurfaceType;

		public IDisposableContent<ParticleSystem> Vfx;

		public bool IsPlayingSfx;

		public long SoundScratchEndTime;

		public long VfxScratchEndTime;
	}
}
