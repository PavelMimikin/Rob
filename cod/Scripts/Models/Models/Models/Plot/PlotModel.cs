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

namespace Models.Models.Plot
{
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

		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotSlotDescription _003CPlotSlotDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotDescription _003CPlotDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotSchemeDescription _003CPlotSchemeDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ArchitectTableModel _003CArchitectTable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<MainBuildingDescription> _003CMainBuildingSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IMainBuildingModel _003CMainBuilding_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<CompoundWallDescription> _003CCompoundWallSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICompoundWallModel _003CCompoundWall_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<OutbuildingSlotDescription, IPrimitiveModel<OutbuildingDescription>> _003COutbuildingSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<OutbuildingSlotDescription, OutbuildingModel> _003COutbuildings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingLootModel _003CMainBuildingLoot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingLootModel _003CCompoundWallLoot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<OutbuildingSlotDescription, BuildingLootModel> _003COutbuildingLoots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CChangeBuildingExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CChangeFurnitureExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBonusModel _003CClanBonus_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VipModel _003CVip_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<PhysicsBodyId> _003CBlockingCollidersBodies_003Ek__BackingField;

		public PlotData Data
		{
			get
			{
				return null;
			}
		}

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public PlotSlotDescription PlotSlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotSlotDescription_003Ek__BackingField;
			}
		}

		public long OwnerPublicId
		{
			get
			{
				return 0L;
			}
		}

		public PlotDescription PlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotDescription_003Ek__BackingField;
			}
		}

		public PlotSchemeDescription PlotSchemeDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotSchemeDescription_003Ek__BackingField;
			}
		}

		public PlotInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public PlotDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public ArchitectTableModel ArchitectTable
		{
			[CompilerGenerated]
			get
			{
				return _003CArchitectTable_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<MainBuildingDescription> MainBuildingSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingSlot_003Ek__BackingField;
			}
		}

		public IMainBuildingModel MainBuilding
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuilding_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<CompoundWallDescription> CompoundWallSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallSlot_003Ek__BackingField;
			}
		}

		public ICompoundWallModel CompoundWall
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWall_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<OutbuildingSlotDescription, IPrimitiveModel<OutbuildingDescription>> OutbuildingSlots
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingSlots_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<OutbuildingSlotDescription, OutbuildingModel> Outbuildings
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildings_003Ek__BackingField;
			}
		}

		public BuildingLootModel MainBuildingLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingLoot_003Ek__BackingField;
			}
		}

		public BuildingLootModel CompoundWallLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallLoot_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<OutbuildingSlotDescription, BuildingLootModel> OutbuildingLoots
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingLoots_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel ChangeBuildingExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeBuildingExpiringResource_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel ChangeFurnitureExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeFurnitureExpiringResource_003Ek__BackingField;
			}
		}

		public ClanBonusModel ClanBonus
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBonus_003Ek__BackingField;
			}
		}

		public VipModel Vip
		{
			[CompilerGenerated]
			get
			{
				return _003CVip_003Ek__BackingField;
			}
		}

		public List<PhysicsBodyId> BlockingCollidersBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CBlockingCollidersBodies_003Ek__BackingField;
			}
		}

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
}
