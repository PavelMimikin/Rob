using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Content;
using Content.ContentWrappers;
using Game.Battle;
using Game.Battle.Cars;
using Game.Battle.ContactType;
using Game.Battle.Entities.BattleCharacter;
using Game.Battle.Entities.BreakableEffect;
using Game.Battle.Entities.Grenade;
using Game.Battle.EntityModel.FirstAidCabinet;
using Game.Battle.EntityModel.Roulette;
using Game.Battle.Equipment.ThrowableItem;
using Game.Battle.Equipment.UsableItem;
using Game.Battle.LocationEffects;
using Game.Battle.ParticleEffect;
using Game.Global;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Locations;
using Game.Realm.SettlementBuilding;
using Models.References;
using Models.References.Location;
using UnityEngine;

namespace Game.ScreenContent
{
	public class BattleScreenLoadedContent : IListLoadedContent
	{
		[CompilerGenerated]
		private sealed class _003CList_003Ed__3 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ILoadedContent _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public BattleScreenLoadedContent _003C_003E4__this;

			private IEnumerator<ILoadedContent> _003C_003E7__wrap1;

			ILoadedContent IEnumerator<ILoadedContent>.Current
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
			public _003CList_003Ed__3(int _003C_003E1__state)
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

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<ILoadedContent> IEnumerable<ILoadedContent>.GetEnumerator()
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
		private sealed class _003CLoadWithLocationAndBattleModelDescription_003Ed__4 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ILoadedContent _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public BattleScreenLoadedContent _003C_003E4__this;

			private LocationDescription location;

			public LocationDescription _003C_003E3__location;

			private BattleModeDescription battleModeDescription;

			public BattleModeDescription _003C_003E3__battleModeDescription;

			private LocationViewDescription _003CviewDescription_003E5__2;

			private SurfaceTypeViewDescriptions _003CsurfaceTypeViewDescriptions_003E5__3;

			private bool _003ChasAnyVigilantNpc_003E5__4;

			private bool _003ChasAnyCamera_003E5__5;

			private bool _003ChasDoors_003E5__6;

			private bool _003CisNeedLoadLaptop_003E5__7;

			private bool _003CisNeedLoadBuyer_003E5__8;

			private List<ILoadedContent>.Enumerator _003C_003E7__wrap8;

			private IEnumerator<ILoadedContent> _003C_003E7__wrap9;

			private IEnumerator<PooledLoadedComponentContent<SkidTrail>> _003C_003E7__wrap10;

			private IEnumerator<PooledLoadedComponentContent<ParticleSystem>> _003C_003E7__wrap11;

			private IEnumerator<FirstAidCabinetViewDescription> _003C_003E7__wrap12;

			private IEnumerator<SettlementBuildingViewDescription> _003C_003E7__wrap13;

			private IEnumerator<EmotionViewDescription> _003C_003E7__wrap14;

			private EmotionViewDescription _003CemotionViewDescription_003E5__16;

			private IEnumerator<PooledLoadedComponentContent<LocationHitParticleView>> _003C_003E7__wrap16;

			private IEnumerator<CharacterSexViewDescription> _003C_003E7__wrap17;

			private HashSet<Models.References.BreakableCollider.BreakableColliderDescription>.Enumerator _003C_003E7__wrap18;

			private IEnumerator<BreakableEffectViewDescription> _003C_003E7__wrap19;

			private IEnumerator<ParticleEffectViewDescription> _003C_003E7__wrap20;

			private IEnumerator<UsableItemViewDescription> _003C_003E7__wrap21;

			private IEnumerator<ThrowableItemViewDescription> _003C_003E7__wrap22;

			private IEnumerator<GrenadeViewDescription> _003C_003E7__wrap23;

			private GrenadeViewDescription _003CgrenadeViewDescription_003E5__25;

			private IEnumerator<RouletteChipViewDescription> _003C_003E7__wrap25;

			private TouchBattleScreenContent _003Ccontent_003E5__27;

			private KeyboardBattleScreenContent _003Ccontent_003E5__28;

			ILoadedContent IEnumerator<ILoadedContent>.Current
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
			public _003CLoadWithLocationAndBattleModelDescription_003Ed__4(int _003C_003E1__state)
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

			private void _003C_003Em__Finally4()
			{
			}

			private void _003C_003Em__Finally5()
			{
			}

			private void _003C_003Em__Finally6()
			{
			}

			private void _003C_003Em__Finally7()
			{
			}

			private void _003C_003Em__Finally8()
			{
			}

			private void _003C_003Em__Finally9()
			{
			}

			private void _003C_003Em__Finally10()
			{
			}

			private void _003C_003Em__Finally11()
			{
			}

			private void _003C_003Em__Finally12()
			{
			}

			private void _003C_003Em__Finally13()
			{
			}

			private void _003C_003Em__Finally14()
			{
			}

			private void _003C_003Em__Finally15()
			{
			}

			private void _003C_003Em__Finally16()
			{
			}

			private void _003C_003Em__Finally17()
			{
			}

			private void _003C_003Em__Finally18()
			{
			}

			private void _003C_003Em__Finally19()
			{
			}

			private void _003C_003Em__Finally20()
			{
			}

			private void _003C_003Em__Finally21()
			{
			}

			private void _003C_003Em__Finally22()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<ILoadedContent> IEnumerable<ILoadedContent>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private readonly GlobalModel _globalModel;

		private readonly BattleScreenContent _content;

		public BattleScreenLoadedContent(GlobalModel globalModel, BattleScreenContent content)
		{
		}

		[IteratorStateMachine(typeof(_003CList_003Ed__3))]
		public IEnumerable<ILoadedContent> List()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CLoadWithLocationAndBattleModelDescription_003Ed__4))]
		public IEnumerable<ILoadedContent> LoadWithLocationAndBattleModelDescription(LocationDescription location, BattleModeDescription battleModeDescription)
		{
			return null;
		}

		private bool HasAnyDoor(LocationDescription location)
		{
			return false;
		}

		private static bool LocationHasAnyCamera(LocationDescription location)
		{
			return false;
		}

		private static bool LocationHasSafeDoor(LocationDescription location)
		{
			return false;
		}

		private static bool LocationHasAnyVigilantNpc(LocationDescription location)
		{
			return false;
		}

		private static bool IsNeedLoadLaptop(LocationDescription location)
		{
			return false;
		}

		private static bool IsNeedLoadBuyer(LocationDescription location)
		{
			return false;
		}
	}
}
