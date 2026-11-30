using System;
using System.Runtime.CompilerServices;
using Game.Battle.Entities.DeferredOpen;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Targets;
using Models.Models.PlotContainer;
using Models.Prediction.BattleInput;
using Models.References.PlotContainers;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.PlotContainer
{
	public class PlotContainerTargetActions
	{
		private readonly PlotContainerModel _plotContainerModel;

		private readonly ObserverRequestModel _observerRequestModel;

		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly LocationPlotContainerDescription _locationPlotContainerDescription;

		private readonly DeferredOpenModel _deferredOpenModel;

		[TupleElementNames(new string[] { "Action", "Open", "Repair" })]
		[CompilerGenerated]
		private readonly ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> _003COpenAndRepair_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003COpen_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CBreach_003Ek__BackingField;

		[TupleElementNames(new string[] { "Action", "Open", "Repair" })]
		public ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> OpenAndRepair
		{
			[CompilerGenerated]
			get
			{
				return _003COpenAndRepair_003Ek__BackingField;
			}
		}

		public TargetAction Open
		{
			[CompilerGenerated]
			get
			{
				return _003COpen_003Ek__BackingField;
			}
		}

		public TargetAction Breach
		{
			[CompilerGenerated]
			get
			{
				return _003CBreach_003Ek__BackingField;
			}
		}

		public PlotContainerTargetActions(PlotContainerModel plotContainerModel, BattleScreenContent battleScreenContent, ObserverRequestModel observerRequestModel, BattleModel battleModel, GlobalModel globalModel)
		{
		}

		private void ExecuteOpen()
		{
		}

		private void Repair()
		{
		}

		private void BreachPlotContainer()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
