using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Models.Models.BreachStateEntity;
using Models.Models.CharacterSlotsModel;
using Models.Models.ClanBattleCharacterTeamModel;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;
using Models.References.Inventory;

namespace Models.Utils.Extensions
{
	public static class BreachEntityExtensions
	{
		[CompilerGenerated]
		private sealed class _003CGetShelvingBreachItems_003Ed__4 : IEnumerable<InventoryItemDescription>, IEnumerable, IEnumerator<InventoryItemDescription>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private InventoryItemDescription _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			InventoryItemDescription IEnumerator<InventoryItemDescription>.Current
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
			public _003CGetShelvingBreachItems_003Ed__4(int _003C_003E1__state)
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

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<InventoryItemDescription> IEnumerable<InventoryItemDescription>.GetEnumerator()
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
		private sealed class _003CGetStorageBreachItems_003Ed__6 : IEnumerable<InventoryItemDescription>, IEnumerable, IEnumerator<InventoryItemDescription>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private InventoryItemDescription _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			InventoryItemDescription IEnumerator<InventoryItemDescription>.Current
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
			public _003CGetStorageBreachItems_003Ed__6(int _003C_003E1__state)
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

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<InventoryItemDescription> IEnumerable<InventoryItemDescription>.GetEnumerator()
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
		private sealed class _003CGetVehicleTrunkBreachItems_003Ed__8 : IEnumerable<InventoryItemDescription>, IEnumerable, IEnumerator<InventoryItemDescription>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private InventoryItemDescription _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			InventoryItemDescription IEnumerator<InventoryItemDescription>.Current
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
			public _003CGetVehicleTrunkBreachItems_003Ed__8(int _003C_003E1__state)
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

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<InventoryItemDescription> IEnumerable<InventoryItemDescription>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		public static bool FindAnyMatchingBreachItem(IEnumerable<InventoryItemDescription> matchingItems, IInventoryModel inventoryModel, out IInventorySlotModel inventorySlotModel)
		{
			inventorySlotModel = null;
			return false;
		}

		public static Func<IEnumerable<InventoryItemDescription>> EmptyBreachItems()
		{
			return null;
		}

		private static IEnumerable<InventoryItemDescription> GetEmptyBreachItems()
		{
			return null;
		}

		public static Func<IEnumerable<InventoryItemDescription>> ShelvingBreachItems()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CGetShelvingBreachItems_003Ed__4))]
		private static IEnumerable<InventoryItemDescription> GetShelvingBreachItems()
		{
			return null;
		}

		public static Func<IEnumerable<InventoryItemDescription>> StorageBreachItems()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CGetStorageBreachItems_003Ed__6))]
		private static IEnumerable<InventoryItemDescription> GetStorageBreachItems()
		{
			return null;
		}

		public static Func<IEnumerable<InventoryItemDescription>> VehicleTrunkBreachItems()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CGetVehicleTrunkBreachItems_003Ed__8))]
		private static IEnumerable<InventoryItemDescription> GetVehicleTrunkBreachItems()
		{
			return null;
		}

		public static bool IsBreachTimerActive(BreachStateEntityModel breachStateEntityModel, long now)
		{
			return false;
		}

		public static bool IsRepairBreachAvailable(BreachStateEntityModel breachStateEntityModel, long now)
		{
			return false;
		}

		public static void SwapValue(this BreachStateEntityModel first, BreachStateEntityModel second)
		{
		}

		public static void SetValue(this BreachStateEntityModel first, BreachStateEntityModel second)
		{
		}

		public static bool ValidateBreachEnemyBase(int entityId, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel)
		{
			return false;
		}

		public static bool ValidateBreachVehicleTrunk(int entityId, int characterId, WorldEntitiesModel worldEntitiesModel, IPartyMemberAccessModel partyMemberAccessModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel)
		{
			return false;
		}

		public static bool ValidateBreachPlotVehicleTrunk(int vehicleTrunkEntityId, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel)
		{
			return false;
		}

		public static bool ValidateRepairBreachEntity(int entityId, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, ICharacterSlotsModel characterSlotsModel)
		{
			return false;
		}

		public static Func<IEnumerable<InventoryItemDescription>> PlotContainerBreachItems()
		{
			return null;
		}
	}
}
