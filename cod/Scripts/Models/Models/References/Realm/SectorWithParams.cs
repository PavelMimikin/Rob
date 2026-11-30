using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Location;
using Models.References.SettlementBuilding;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class SectorWithParams
	{
		[CompilerGenerated]
		private readonly Func<SectorDescription> _003CSectorFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SectorParams _003CSectorParams_003Ek__BackingField;

		public Func<SectorDescription> SectorFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorFunc_003Ek__BackingField;
			}
		}

		public SectorDescription Sector
		{
			get
			{
				return null;
			}
		}

		public SectorParams SectorParams
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorParams_003Ek__BackingField;
			}
		}

		public SectorWithParams(Func<SectorDescription> sectorFunc, SectorParams sectorParams)
		{
		}

		public static SectorWithParams New(SectorDescription sector, TierDescription tier, bool isEnabled, float buyerSectorModifier, IReadOnlyDictionary<SettlementDescription, LocationDescription> locations, IReadOnlyDictionary<SettlementDescription, IReadOnlyList<SettlementBuildingDescription>> buildings)
		{
			return null;
		}
	}
}
