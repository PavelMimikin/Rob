using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using Utils.Geometry;
using Utils.InstancedRendering.Data;

namespace Utils.InstancedRendering
{
	public static class InstancedRendererFactory
	{
		public static bool CanCreateRenderer()
		{
			return false;
		}

		public static InstancedRendererBase CreateRenderer(bool tryUseRendererIndirect, List<InstancedPrototype> instancedPrototypes, InstancesPerPrototype[] instancesPerPrototypes, List<OrientedBoundingRect> dynamicCullingRects, bool isLodCrossFadeEnabled, bool isShadowsEnabled, bool isDebugLodsEnabled, out INativeDisposable[] disposableData, float visibleDistanceFactor, float distanceForLodCalculations, uint renderingLayerMask, Shader depthPrePassShader)
		{
			disposableData = null;
			return null;
		}
	}
}
