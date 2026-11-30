using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;

namespace Game.Rendering.SDFEffects
{
	public class SDFEffectsContextItem : ContextItem
	{
		public List<SDFEffectView> OneFrameWaterEmitters;

		public BufferHandle EmitterSDFs;

		public BufferHandle EmitterCellCounts;

		public BufferHandle EmitterCellSdfIndices;

		public float2 GridOriginWS;

		public int SdfCount;

		public int CellSdfStride;

		public override void Reset()
		{
		}
	}
}
