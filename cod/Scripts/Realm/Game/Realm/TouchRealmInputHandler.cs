using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Global;
using Game.Realm.Map;
using Game.Realm.Map.Camera;
using Game.Realm.Sectors;
using Game.UI;
using Inputs;
using Models.References.Location;

namespace Game.Realm
{
	public class TouchRealmInputHandler : IInputHandler
	{
		private readonly RealmModel _realmModel;

		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public TouchRealmInputHandler(GlobalModel globalModel, RealmModel realmModel, TouchRealmUiView uiView, ClickableItemsModel<LocationDescription> markerItems, InputActions.BattleActions actions, RealmScreenView realmScreenView, RealmGridView realmGridView, RealmScreenContent realmScreenContent, MapCameraSettingsViewDescription cameraSettings)
		{
		}

		private void OnSelect(LocationDescription description)
		{
		}
	}
}
