using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Entities.Plot;
using Game.Battle.Target;
using Game.Locations;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.SettlementBuilder
{
	public class CargoExchangeWorkbenchView : MonoBehaviour, IRoomCulledView
	{
		[Serializable]
		public struct CargoExchangeWorkbenchSlotsContent
		{
			[field: SerializeField]
			public List<CargoExchangeWorkbenchCargoSlotContent> CargoSlots
			{
				[IsReadOnly]
				get;
				private set; }
		}

		[Serializable]
		public struct CargoExchangeWorkbenchCargoSlotContent
		{
			[field: SerializeField]
			public EnumStateElement<PlotUpgradeContentState> State
			{
				[IsReadOnly]
				get;
				private set; }

			[field: SerializeField]
			public Transform CargoParent
			{
				[IsReadOnly]
				get;
				private set; }

			[field: SerializeField]
			public Transform Timer
			{
				[IsReadOnly]
				get;
				private set; }
		}

		[Serializable]
		public struct CargoExchangeWorkbenchSpeedupToolContent
		{
			[field: SerializeField]
			public EnumStateElement<PlotUpgradeContentState> State
			{
				[IsReadOnly]
				get;
				private set; }

			[field: SerializeField]
			public Transform VfxRoot
			{
				[IsReadOnly]
				get;
				private set; }
		}

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform MainSlotCargoParent { get; private set; }

		[field: SerializeField]
		public Transform MainSlotTimer { get; private set; }

		[field: SerializeField]
		public List<CargoExchangeWorkbenchSlotsContent> AdditionalSlotUpgradeContents { get; private set; }

		[field: SerializeField]
		public List<CargoExchangeWorkbenchSpeedupToolContent> SpeedupUpgradeContents { get; private set; }

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public GameObject SoundEmitter { get; private set; }

		public void SetRoomCulled(bool value)
		{
		}
	}
}
