using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Utils.MinimapRenderer
{
	public class MinimapRenderPass : ScriptableRenderPass
	{
		private class PassData
		{
			public Matrix4x4 WorldToCameraMatrix;

			public Matrix4x4 ProjectionMatrix;

			public Color ClearColor;

			public List<Renderer> MapMeshes;

			public HashSet<Renderer> Renderers;

			public HashSet<Renderer> RenderersOnBorder;

			public List<Renderer> VisibleMarkersInCameraFrustumReused;

			public Rect MinimapBorderRect;

			public Comparison<Renderer> FrontToBackComparision;

			public Plane[] CameraPlanesCache;
		}

		private readonly Comparison<Renderer> _frontToBackComparison;

		private readonly Color _minimapBackgroundColor;

		private readonly Plane[] _cameraPlanesCache;

		private readonly List<Renderer> _visibleMarkersInCameraFrustum;

		private Rect _minimapBorderRect;

		private Camera _minimapCamera;

		private List<Renderer> _mapMeshes;

		private MinimapRenderersModel _minimapRenderersModel;

		private RTHandle _minimapRTHandle;

		public void Initialize(RenderTexture minimapRenderTexture, Camera minimapCamera, Renderer[] mapMeshes, MinimapRenderersModel minimapRenderersModel, Rect minimapBorderRect)
		{
		}

		public void Dispose()
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void ExecutePass(PassData data, RasterGraphContext context)
		{
		}

		private static void DrawRendererList(HashSet<Renderer> rendererList, List<Renderer> visibleMarkersInCameraFrustumReused, Plane[] cameraPlanesCache, Comparison<Renderer> frontToBackComparision, RasterCommandBuffer commandBuffer)
		{
		}

		private static int FrontToBackComparison(Renderer renderer0, Renderer renderer1)
		{
			return 0;
		}
	}
}
