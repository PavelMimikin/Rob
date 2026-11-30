using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Building.Models;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.CrouchStandUp;
using Models.Models.LootObjectModel.Random;
using Models.Models.LootObjectModel.Static;
using Models.Models.PhysicsScene;
using Network.Connection;

namespace Game.Battle.Entities.Building.Updaters
{
	public class BuildingEntityViewUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		[CompilerGenerated]
		private sealed class _003CGetRandomLootUpdaters_003Ed__3 : IEnumerable<IStoppedUpdater>, IEnumerable, IEnumerator<IStoppedUpdater>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private IStoppedUpdater _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private BuildingEntityModel entityModel;

			public BuildingEntityModel _003C_003E3__entityModel;

			private UpdaterPool updaterPool;

			public UpdaterPool _003C_003E3__updaterPool;

			private IRegisterDisposable registerDisposable;

			public IRegisterDisposable _003C_003E3__registerDisposable;

			private BattleModel battleModel;

			public BattleModel _003C_003E3__battleModel;

			private LocationScreenViewModel locationScreenViewModel;

			public LocationScreenViewModel _003C_003E3__locationScreenViewModel;

			private GlobalScreenContent globalScreenContent;

			public GlobalScreenContent _003C_003E3__globalScreenContent;

			private BattleScreenContent battleScreenContent;

			public BattleScreenContent _003C_003E3__battleScreenContent;

			private ITargetSubsystem targetSubsystem;

			public ITargetSubsystem _003C_003E3__targetSubsystem;

			private PersonalNotificationModel personalNotificationModel;

			public PersonalNotificationModel _003C_003E3__personalNotificationModel;

			private GlobalUISoundModel uiSoundModel;

			public GlobalUISoundModel _003C_003E3__uiSoundModel;

			private ScopesLoadingModel scopesLoadingModel;

			public ScopesLoadingModel _003C_003E3__scopesLoadingModel;

			private IEnumerator<RandomLootObjectModel> _003C_003E7__wrap1;

			IStoppedUpdater IEnumerator<IStoppedUpdater>.Current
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
			public _003CGetRandomLootUpdaters_003Ed__3(int _003C_003E1__state)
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
			IEnumerator<IStoppedUpdater> IEnumerable<IStoppedUpdater>.GetEnumerator()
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
		private sealed class _003CGetStaticLootUpdaters_003Ed__4 : IEnumerable<IStoppedUpdater>, IEnumerable, IEnumerator<IStoppedUpdater>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private IStoppedUpdater _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private BuildingEntityModel entityModel;

			public BuildingEntityModel _003C_003E3__entityModel;

			private UpdaterPool updaterPool;

			public UpdaterPool _003C_003E3__updaterPool;

			private IRegisterDisposable registerDisposable;

			public IRegisterDisposable _003C_003E3__registerDisposable;

			private LocationScreenViewModel locationScreenViewModel;

			public LocationScreenViewModel _003C_003E3__locationScreenViewModel;

			private GlobalScreenContent globalScreenContent;

			public GlobalScreenContent _003C_003E3__globalScreenContent;

			private BattleScreenContent battleScreenContent;

			public BattleScreenContent _003C_003E3__battleScreenContent;

			private BattleModel battleModel;

			public BattleModel _003C_003E3__battleModel;

			private ITargetSubsystem targetSubsystem;

			public ITargetSubsystem _003C_003E3__targetSubsystem;

			private PersonalNotificationModel personalNotificationModel;

			public PersonalNotificationModel _003C_003E3__personalNotificationModel;

			private GlobalUISoundModel uiSoundModel;

			public GlobalUISoundModel _003C_003E3__uiSoundModel;

			private IEnumerator<StaticLootObjectModel> _003C_003E7__wrap1;

			IStoppedUpdater IEnumerator<IStoppedUpdater>.Current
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
			public _003CGetStaticLootUpdaters_003Ed__4(int _003C_003E1__state)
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
			IEnumerator<IStoppedUpdater> IEnumerable<IStoppedUpdater>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private readonly List<IStoppedUpdater> _updaters;

		public BuildingEntityViewUpdater Init(BuildingEntityModel entityModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable, ITargetSubsystem targetSubsystem, PhysicsSceneModel physicsSceneModel, LocationScreenViewModel locationScreenViewModel, CrouchStandUpModel crouchStandUpModel, GlobalScreenContent globalScreenContent, InputActions inputActions, IRoomConnection battleRoomConnection, INow now, UpdaterPool updaterPool)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		[IteratorStateMachine(typeof(_003CGetRandomLootUpdaters_003Ed__3))]
		private static IEnumerable<IStoppedUpdater> GetRandomLootUpdaters(BuildingEntityModel entityModel, IRegisterDisposable registerDisposable, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ScopesLoadingModel scopesLoadingModel, UpdaterPool updaterPool)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CGetStaticLootUpdaters_003Ed__4))]
		private static IEnumerable<IStoppedUpdater> GetStaticLootUpdaters(BuildingEntityModel entityModel, IRegisterDisposable registerDisposable, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool)
		{
			return null;
		}

		protected override void OnUpdate()
		{
		}

		public void Stop()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
