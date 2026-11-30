using System.Collections.Generic;
using System.Collections.ObjectModel;
using Kefir.InspectorAttributes;
using Models.References;
using Models.References.Builder;
using Models.References.Location;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.DeathDialog
{
	public class DeathScreenLocalizations : ScriptableObject, ISerializationCallbackReceiver
	{
		private readonly Dictionary<LocationDescription, LocalizedString> _locationsRespawnsDictionary;

		private readonly Dictionary<string, LocalizedString> _mainBuildingRespawnsDictionary;

		private readonly Dictionary<OutbuildingSlotDescription, LocalizedString> _outBuildingsRespawnsDictionary;

		private readonly Dictionary<UserTargetBattleDescription, LocalizedString> _targetBattlesRespawnsDictionary;

		[field: SerializeField]
		public LocalizedString ArrestTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString ArrestDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString DeadTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString DeadByPlayerWithoutLossLootDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString DeadSurrenderedByCopDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString BribeTitle { get; private set; }

		[field: SerializeField]
		public Text<string> BribeDescription { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Выход из локации, когда ты не на своей", null)]
		public LocalizedString LeaveBattleTitle { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Респавн у себя дома, когда ты в чужой локации", null)]
		public LocalizedString AtHomeRespawnTitle { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Респавн у себя дома, когда ты в своей локации с пустым участком", null)]
		public LocalizedString EmptyPlotRespawnTitle { get; private set; }

		[field: SerializeField]
		private LocationRespawnLocalization[] LocationsRespawns { get; set; }

		[field: SerializeField]
		private MainBuildingSlotLocalization[] MainBuildingRespawns { get; set; }

		[field: SerializeField]
		private OutBuildingSlotLocalization[] OutBuildingsRespawns { get; set; }

		[field: SerializeField]
		private TargetBattlesLocalization[] TargetBattlesRespawns { get; set; }

		public ReadOnlyDictionary<LocationDescription, LocalizedString> LocationsRespawnsDictionary { get; private set; }

		public ReadOnlyDictionary<string, LocalizedString> MainBuildingRespawnsDictionary { get; private set; }

		public ReadOnlyDictionary<OutbuildingSlotDescription, LocalizedString> OutBuildingsRespawnsDictionary { get; private set; }

		public ReadOnlyDictionary<UserTargetBattleDescription, LocalizedString> TargetBattlesRespawnsDictionary { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
