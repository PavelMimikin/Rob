using System;
using System.Runtime.CompilerServices;
using Models.References.Realm;
using References.Attributes;

namespace Models.References.City
{
	[BinarySerializable]
	public class CityConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxSectorsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxSectorSettlementsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<SectorDescription> _003CCentralSectorFunc_003Ek__BackingField;

		public int MaxSectorsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxSectorsCount_003Ek__BackingField;
			}
		}

		public int MaxSectorSettlementsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxSectorSettlementsCount_003Ek__BackingField;
			}
		}

		public Func<SectorDescription> CentralSectorFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCentralSectorFunc_003Ek__BackingField;
			}
		}

		public SectorDescription CentralSector
		{
			get
			{
				return null;
			}
		}

		public CityConfig(int maxSectorsCount, int maxSectorSettlementsCount, Func<SectorDescription> centralSectorFunc)
		{
		}

		public bool IsCentralSector(SectorDescription sector)
		{
			return false;
		}
	}
}
