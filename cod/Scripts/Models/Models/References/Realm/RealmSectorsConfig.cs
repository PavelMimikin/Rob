using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class RealmSectorsConfig
	{
		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<SectorDescription, HashSet<SectorDescription>>> _003CSectorsLazy_003Ek__BackingField;

		public Lazy<IReadOnlyDictionary<SectorDescription, HashSet<SectorDescription>>> SectorsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<SectorDescription, HashSet<SectorDescription>> Sectors
		{
			get
			{
				return null;
			}
		}

		public RealmSectorsConfig(Lazy<IReadOnlyDictionary<SectorDescription, HashSet<SectorDescription>>> sectorsLazy)
		{
		}

		public IEnumerable<SectorDescription> GetConnectedSectors(SectorDescription sector)
		{
			return null;
		}

		public bool IsConnected(SectorDescription first, SectorDescription second)
		{
			return false;
		}
	}
}
