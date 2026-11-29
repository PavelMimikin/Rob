using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.ArchitectTable;
using Models.Models.BuildingLoot;
using Models.Models.ClanBonus;
using Models.Models.CompoundWallModel;
using Models.Models.ExpiringResource;
using Models.Models.MainBuildingModel;
using Models.Models.Outbuilding;
using Models.Models.PlotCarGarage;
using Models.Models.PlotCarModel;
using Models.Models.PlotDestroy;
using Models.Models.PlotHelicopter;
using Models.Models.PlotHelicopterGarage;
using Models.Models.PlotInitialize;
using Models.Models.PrimitiveModel;
using Models.Models.Vip;
using Models.Physics.PhysicsBodies;
using Models.References;
using Models.References.Builder;
using Models.References.Plot;

namespace Models.Models.Plot;

public class PlotModel
{
	[CompilerGenerated]
	private sealed class _003CGetPlotCars_003Ed__66 : IEnumerable<IPlotCarModel>, IEnumerable, IEnumerator<IPlotCarModel>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IPlotCarModel _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public PlotModel _003C_003E4__this;

		private PlotCarGarageModel _003CmainBuildingCarGarage_003E5__2;

		private IEnumerator<PlotCarSlotDescription> _003C_003E7__wrap2;

		private IEnumerator<OutbuildingSlotDescription> _003C_003E7__wrap3;

		IPlotCarModel IEnumerator<IPlotCarModel>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetPlotCars_003Ed__66(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		private void _003C_003Em__Finally2()
		{
		}

		private void _003C_003Em__Finally3()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<IPlotCarModel> IEnumerable<IPlotCarModel>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetPlotHelicopters_003Ed__67 : IEnumerable<PlotHelicopterModel>, IEnumerable, IEnumerator<PlotHelicopterModel>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private PlotHelicopterModel _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public PlotModel _003C_003E4__this;

		private IEnumerator<OutbuildingSlotDescription> _003C_003E7__wrap1;

		private PlotHelicopterGarageModel _003CoutbuildingGarage_003E5__3;

		private IEnumerator<PlotHelicopterSlotDescription> _003C_003E7__wrap3;

		PlotHelicopterModel IEnumerator<PlotHelicopterModel>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetPlotHelicopters_003Ed__67(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		private void _003C_003Em__Finally2()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<PlotHelicopterModel> IEnumerable<PlotHelicopterModel>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private readonly PlotData _data;

	public PlotData Data => null;

	public int Id { get; }

	public PlotSlotDescription PlotSlotDescription { get; }

	public long OwnerPublicId => 0L;

	public PlotDescription PlotDescription { get; }

	public PlotSchemeDescription PlotSchemeDescription { get; }

	public PlotInitializeModel InitializeModel { get; }

	public PlotDestroyModel DestroyModel { get; }

	public ArchitectTableModel ArchitectTable { get; }

	public IPrimitiveModel<MainBuildingDescription> MainBuildingSlot { get; }

	public IMainBuildingModel MainBuilding { get; }

	public IPrimitiveModel<CompoundWallDescription> CompoundWallSlot { get; }

	public ICompoundWallModel CompoundWall { get; }

	public IReadOnlyDictionary<OutbuildingSlotDescription, IPrimitiveModel<OutbuildingDescription>> OutbuildingSlots { get; }

	public IReadOnlyDictionary<OutbuildingSlotDescription, OutbuildingModel> Outbuildings { get; }

	public BuildingLootModel MainBuildingLoot { get; }

	public BuildingLootModel CompoundWallLoot { get; }

	public IReadOnlyDictionary<OutbuildingSlotDescription, BuildingLootModel> OutbuildingLoots { get; }

	public ExpiringResourceModel ChangeBuildingExpiringResource { get; }

	public ExpiringResourceModel ChangeFurnitureExpiringResource { get; }

	public ClanBonusModel ClanBonus { get; }

	public VipModel Vip { get; }

	public List<PhysicsBodyId> BlockingCollidersBodies { get; }

	public PlotModel(int id, PlotDescription plotDescription, PlotSchemeDescription plotSchemeDescription, PlotData data)
	{
	}

	[IteratorStateMachine(typeof(_003CGetPlotCars_003Ed__66))]
	public IEnumerable<IPlotCarModel> GetPlotCars()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetPlotHelicopters_003Ed__67))]
	public IEnumerable<PlotHelicopterModel> GetPlotHelicopters()
	{
		return null;
	}
}
