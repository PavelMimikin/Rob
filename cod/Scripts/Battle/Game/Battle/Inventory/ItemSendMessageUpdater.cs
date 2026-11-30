using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Now;
using Framework.Core.Unit;
using Framework.Ecs.Message;
using Framework.Value.Values;
using Game.Battle.EntityModel.VehicleBench;
using Game.Common;
using Game.Global;
using Game.Shared.Models;
using Models.Models.InventorySlotModel;
using Models.Models.PlotVehicleModel;
using Models.References.Car;
using Models.References.Inventory;
using Network.Connection;

namespace Game.Battle.Inventory
{
	public class ItemSendMessageUpdater : IUpdater
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass61_0
		{
			public BuilderItemMoveContext builderMoveContext;

			public IInventorySlotModel replacedInventoryItemSlot;

			public InventoryItemMoveContext inventoryMoveContext;

			public ItemSendMessageUpdater _003C_003E4__this;

			internal void _003CSwapBuilderWithInventory_003Eb__0()
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CNeedShowModalOnBuilderSwap_003Ed__62 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, bool>> _003C_003Et__builder;

			public BuilderItemMoveContext builderMoveContext;

			public ItemSendMessageUpdater _003C_003E4__this;

			public InventoryItemMoveContext inventoryMoveContext;

			public IInventorySlotModel replacedInventoryItemSlot;

			private object _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendCheckSpawnLootOnBuilderSwap_003Ed__63 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, bool>> _003C_003Et__builder;

			public ItemSendMessageUpdater _003C_003E4__this;

			public BuilderItemMoveContext builderMoveContext;

			public InventoryItemMoveContext inventoryMoveContext;

			public IInventorySlotModel replacedInventoryItemSlot;

			private BlockedSlotsModel _003CblockedSlotsModel_003E5__2;

			private object _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__72 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<IValue, IValue>> _003C_003Et__builder;

			public ItemSendMessageUpdater _003C_003E4__this;

			public IItemMoveContext slot;

			public IMessage message;

			private BlockedSlotsModel _003CblockedSlotsModel_003E5__2;

			private object _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__73 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<IValue, IValue>> _003C_003Et__builder;

			public ItemSendMessageUpdater _003C_003E4__this;

			public IItemMoveContext slot1;

			public IItemMoveContext slot2;

			public IMessage message;

			private BlockedSlotsModel _003CblockedSlotsModel_003E5__2;

			private object _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__74 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ItemSendMessageUpdater _003C_003E4__this;

			public IReadOnlyList<IItemMoveContext> slots;

			public IMessage message;

			private BlockedSlotsModel _003CblockedSlotsModel_003E5__2;

			private object _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSwapBuilderWithInventory_003Ed__61 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BuilderItemMoveContext builderMoveContext;

			public IInventorySlotModel replacedInventoryItemSlot;

			public InventoryItemMoveContext inventoryMoveContext;

			public ItemSendMessageUpdater _003C_003E4__this;

			private _003C_003Ec__DisplayClass61_0 _003C_003E8__1;

			private object _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTraderToEquip_003Ed__31 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ItemSendMessageUpdater _003C_003E4__this;

			public TraderItemMoveContext from;

			public EquipItemMoveContext to;

			public int count;

			public int totalPrice;

			private object _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTraderToInventory_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ItemSendMessageUpdater _003C_003E4__this;

			public TraderItemMoveContext from;

			public InventoryItemMoveContext to;

			public int count;

			public int totalPrice;

			private object _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTraderToPocket_003Ed__32 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ItemSendMessageUpdater _003C_003E4__this;

			public TraderItemMoveContext from;

			public PocketItemMoveContext to;

			public int count;

			public int totalPrice;

			private object _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CUnsetInventoryItem_003Ed__33 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public InventoryItemMoveContext from;

			public ItemSendMessageUpdater _003C_003E4__this;

			private bool _003CisCash_003E5__2;

			private int _003Camount_003E5__3;

			private object _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CUseConsumableItem_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public IInventoryItemMoveContext from;

			public ItemSendMessageUpdater _003C_003E4__this;

			public int inventoryEntityId;

			private InventoryItemDescription _003Citem_003E5__2;

			private object _003C_003Eu__1;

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

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly ItemMoveModel _model;

		private readonly IRoomConnection _roomConnection;

		private readonly InputActions _inputActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleUISoundModel _uiSoundModel;

		private readonly VehicleOwnersModel _vehicleOwnersModel;

		private readonly INow _now;

		public ItemSendMessageUpdater(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, IRoomConnection roomConnection, InputActions inputActions)
		{
		}

		public void Update()
		{
		}

		private void PlayDropSound(IItemMoveContext from)
		{
		}

		[AsyncStateMachine(typeof(_003CUseConsumableItem_003Ed__14))]
		private void UseConsumableItem(IInventoryItemMoveContext from, int inventoryEntityId)
		{
		}

		private void CarBenchToInventory(CarBenchItemMoveContext from, InventoryItemMoveContext to)
		{
		}

		private void InventoryToCarBench(InventoryItemMoveContext from, CarBenchItemMoveContext to)
		{
		}

		private void HelicopterBenchToInventory(HelicopterBenchItemMoveContext from, InventoryItemMoveContext to)
		{
		}

		private void InventoryToHelicopterBench(InventoryItemMoveContext from, HelicopterBenchItemMoveContext to)
		{
		}

		private void CarBenchToCarBench(CarBenchItemMoveContext from, CarBenchItemMoveContext to)
		{
		}

		private void HelicopterBenchToHelicopterBench(HelicopterBenchItemMoveContext from, HelicopterBenchItemMoveContext to)
		{
		}

		private bool TryShowAttentionForUnsetCarBench(CarBenchItemMoveContext from)
		{
			return false;
		}

		private void CheckShowAttentionRemoveVehicle(IPlotVehicleModel plotVehicleModel, IMessage message, IItemMoveContext from, IItemMoveContext to, int benchEntityId)
		{
		}

		private void CheckShowAttentionReuseVehicle(IPlotVehicleModel plotVehicleModel, IMessage message, IItemMoveContext from, IItemMoveContext to, int benchEntityId)
		{
		}

		private void CheckShowAttentionReplaceVehicle(IPlotVehicleModel plotVehicleModel, CarSlotDescription newCar, IMessage message, IItemMoveContext from, IItemMoveContext to, int benchEntityId)
		{
		}

		private void CheckShowAttentionReuseAndReplaceVehicle(IPlotVehicleModel fromPlotVehicleModel, IPlotVehicleModel toPlotVehicleModel, CarSlotDescription fromCar, CarSlotDescription toCar, IMessage message, IItemMoveContext from, IItemMoveContext to, int fromEntityId, int toEntityId)
		{
		}

		private void InventoryToCollection(InventoryItemMoveContext from, CollectionItemMoveContext to)
		{
		}

		private void EquipToCollection(EquipItemMoveContext from, CollectionItemMoveContext to)
		{
		}

		private void PocketToCollection(PocketItemMoveContext from, CollectionItemMoveContext to)
		{
		}

		private void InventoryToLaunderingMoneyWorkbench(InventoryItemMoveContext from, int entityTo)
		{
		}

		[AsyncStateMachine(typeof(_003CTraderToInventory_003Ed__30))]
		private void TraderToInventory(TraderItemMoveContext from, InventoryItemMoveContext to, int count, int totalPrice)
		{
		}

		[AsyncStateMachine(typeof(_003CTraderToEquip_003Ed__31))]
		private void TraderToEquip(TraderItemMoveContext from, EquipItemMoveContext to, int count, int totalPrice)
		{
		}

		[AsyncStateMachine(typeof(_003CTraderToPocket_003Ed__32))]
		private void TraderToPocket(TraderItemMoveContext from, PocketItemMoveContext to, int count, int totalPrice)
		{
		}

		[AsyncStateMachine(typeof(_003CUnsetInventoryItem_003Ed__33))]
		private void UnsetInventoryItem(InventoryItemMoveContext from)
		{
		}

		private void OnTraderBuyResult(IEither<IValue, IValue> result, TraderItemMoveContext from, int totalPrice)
		{
		}

		private void InventoryToInventory(InventoryItemMoveContext from, InventoryItemMoveContext to, int count)
		{
		}

		private void InventoryToEquip(InventoryItemMoveContext from, EquipItemMoveContext to, int count)
		{
		}

		private void InventoryToPocket(InventoryItemMoveContext from, PocketItemMoveContext to, int count)
		{
		}

		private void InventoryToCarUpgrades(InventoryItemMoveContext from, CarUpgradeMoveContext to)
		{
		}

		private void CarUpgradesToInventory(CarUpgradeMoveContext from, InventoryItemMoveContext to)
		{
		}

		private void EquipToInventory(EquipItemMoveContext from, InventoryItemMoveContext to, int count)
		{
		}

		private void PocketToInventory(PocketItemMoveContext from, InventoryItemMoveContext to, int count)
		{
		}

		private void EquipToEquip(EquipItemMoveContext from, EquipItemMoveContext to, int count)
		{
		}

		private void PocketToPocket(PocketItemMoveContext from, PocketItemMoveContext to, int count)
		{
		}

		private void ExternalToInventory(ExternalItemMoveContext from, InventoryItemMoveContext to, int count)
		{
		}

		private void InventoryToExternal(InventoryItemMoveContext from, ExternalItemMoveContext to, int count)
		{
		}

		private void CopSalaryToInventory(CopSalaryItemMoveContext from, InventoryItemMoveContext to, int count)
		{
		}

		private void CopSalaryToEquip(CopSalaryItemMoveContext from, EquipItemMoveContext to, int count)
		{
		}

		private void CopSalaryToPocket(CopSalaryItemMoveContext from, PocketItemMoveContext to, int count)
		{
		}

		private void RouletteInventoryToInventory(ChipsItemMoveContext from, InventoryItemMoveContext to, int count)
		{
		}

		private void ExternalToExternal(ExternalItemMoveContext from, ExternalItemMoveContext to, int count)
		{
		}

		private void ExternalToEquip(ExternalItemMoveContext from, EquipItemMoveContext to, int count)
		{
		}

		private void ExternalToPocket(ExternalItemMoveContext from, PocketItemMoveContext to, int count)
		{
		}

		private void PocketToExternal(PocketItemMoveContext from, ExternalItemMoveContext to, int count)
		{
		}

		private void EquipToExternal(EquipItemMoveContext from, ExternalItemMoveContext to, int count)
		{
		}

		private void UnsetBuilder(BuilderItemMoveContext from)
		{
		}

		private void InventoryToBuilder(InventoryItemMoveContext from, BuilderItemMoveContext to, int count)
		{
		}

		private void BuilderToInventory(BuilderItemMoveContext from, InventoryItemMoveContext to, int count)
		{
		}

		private void BuilderToBuilder(BuilderItemMoveContext from, BuilderItemMoveContext to, int count)
		{
		}

		private void CarUpgradeToCarUpgrade(CarUpgradeMoveContext from, CarUpgradeMoveContext to, int count)
		{
		}

		private bool HasMoveBuilderSlotModalDialog(BuilderItemMoveContext builderMoveContext, Action confirmAction)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CSwapBuilderWithInventory_003Ed__61))]
		private void SwapBuilderWithInventory(BuilderItemMoveContext builderMoveContext, InventoryItemMoveContext inventoryMoveContext, IInventorySlotModel replacedInventoryItemSlot)
		{
		}

		[AsyncStateMachine(typeof(_003CNeedShowModalOnBuilderSwap_003Ed__62))]
		private IAwaiter<IEither<Unit, bool>> NeedShowModalOnBuilderSwap(BuilderItemMoveContext builderMoveContext, InventoryItemMoveContext inventoryMoveContext, IInventorySlotModel replacedInventoryItemSlot)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSendCheckSpawnLootOnBuilderSwap_003Ed__63))]
		private IAwaiter<IEither<Unit, bool>> SendCheckSpawnLootOnBuilderSwap(BuilderItemMoveContext builderMoveContext, InventoryItemMoveContext inventoryMoveContext, IInventorySlotModel replacedInventoryItemSlot)
		{
			return null;
		}

		private IEither<Unit, bool> ClientSideCheck(bool result)
		{
			return null;
		}

		private bool TryShowPlotVehicleRequestExceededLimitNotification()
		{
			return false;
		}

		private void InventoryItemToDefenseBlockModule(InventoryItemMoveContext from, DefenseBlockModuleItemMoveContext to)
		{
		}

		private void DefenseBlockModuleToInventoryItem(DefenseBlockModuleItemMoveContext from, InventoryItemMoveContext to)
		{
		}

		private void DefenseBlockModuleToDefenseBlockModule(DefenseBlockModuleItemMoveContext from, DefenseBlockModuleItemMoveContext to)
		{
		}

		private void InventoryItemToSpecialModule(InventoryItemMoveContext from, SpecialModuleItemMoveContext to)
		{
		}

		private void SpecialModuleToInventoryItem(SpecialModuleItemMoveContext from, InventoryItemMoveContext to)
		{
		}

		private void SpecialModuleToSpecialModule(SpecialModuleItemMoveContext from, SpecialModuleItemMoveContext to)
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__72))]
		private IAwaiter<IEither<IValue, IValue>> SendMessage(IMessage message, IItemMoveContext slot)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__73))]
		private IAwaiter<IEither<IValue, IValue>> SendMessage(IMessage message, IItemMoveContext slot1, IItemMoveContext slot2)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__74))]
		private void SendMessage(IMessage message, IReadOnlyList<IItemMoveContext> slots)
		{
		}
	}
}
