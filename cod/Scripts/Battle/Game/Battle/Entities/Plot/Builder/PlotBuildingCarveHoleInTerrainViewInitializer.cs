using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Core;
using Game.Battle.EntityModel.Plot;
using Game.Locations;
using Models.References;
using Models.References.Builder;
using UnityEngine;
using Utils.MeshTransformationTool;

namespace Game.Battle.Entities.Plot.Builder
{
	public static class PlotBuildingCarveHoleInTerrainViewInitializer
	{
		private class MeshContainer
		{
			public Mesh GeneratedMesh;

			public Mesh GeneratedLodMesh;

			public CancellationTokenSource Cancellation;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CCutoutAndSimplify_003Ed__1 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public MeshTransformationTool meshTool;

			public Mesh originalMesh;

			public Obb[] obbs;

			public MeshContainer container;

			public IDisposable dMesh;

			public LocationPlotSpotView plotSpotView;

			public IDisposable dLodMesh;

			private TaskAwaiter<MeshResult> _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static void Initialize(BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, PlotSlotDescription description, Dictionary<PlotConstructionSlotDescription, IReadOnlyList<TerrainCarveZoneDescription>> terrainCarveZones, out LocationPlotSpotView dirtySpotView, IDisposable dMesh, IDisposable dLodMesh, IRegisterDisposable rdMesh, IRegisterDisposable rdLodMesh, IRegisterDisposable registerDisposable)
		{
			dirtySpotView = null;
		}

		[AsyncStateMachine(typeof(_003CCutoutAndSimplify_003Ed__1))]
		private static void CutoutAndSimplify(Mesh originalMesh, Obb[] obbs, LocationPlotSpotView plotSpotView, MeshTransformationTool meshTool, MeshContainer container, IDisposable dMesh, IDisposable dLodMesh)
		{
		}
	}
}
