using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Location;
using Models.References.SettlementBuilding;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class SectorParams
	{
		[CompilerGenerated]
		private readonly Func<TierDescription> _003CTierFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBuyerSectorModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<SettlementDescription, LocationDescription>> _003CLocationsLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<SettlementDescription, IReadOnlyList<SettlementBuildingDescription>>> _003CBuildingsLazy_003Ek__BackingField;

		public Func<TierDescription> TierFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTierFunc_003Ek__BackingField;
			}
		}

		public TierDescription Tier
		{
			get
			{
				return null;
			}
		}

		public bool IsEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CIsEnabled_003Ek__BackingField;
			}
		}

		public float BuyerSectorModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyerSectorModifier_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<SettlementDescription, LocationDescription>> LocationsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<SettlementDescription, LocationDescription> Locations
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyDictionary<SettlementDescription, IReadOnlyList<SettlementBuildingDescription>>> BuildingsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildingsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<SettlementDescription, IReadOnlyList<SettlementBuildingDescription>> Buildings
		{
			get
			{
				return null;
			}
		}

		public SectorParams(Func<TierDescription> tierFunc, bool isEnabled, float buyerSectorModifier, Lazy<IReadOnlyDictionary<SettlementDescription, LocationDescription>> locationsLazy, Lazy<IReadOnlyDictionary<SettlementDescription, IReadOnlyList<SettlementBuildingDescription>>> buildingsLazy)
		{
		}
	}
}
