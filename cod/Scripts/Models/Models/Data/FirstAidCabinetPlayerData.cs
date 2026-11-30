using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Set;
using Models.References.Builder;
using Models.References.FirstAidCabinet;

namespace Models.Data
{
	public class FirstAidCabinetPlayerData : CompositeData
	{
		[CompilerGenerated]
		private readonly DictionaryData<OutbuildingSlotDescription, ISetData<FirstAidCabinetSlotDescription>> _003COutbuildingFirstAidCabinets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<FirstAidCabinetSlotDescription> _003CMainBuildingFirstAidCabinets_003Ek__BackingField;

		public DictionaryData<OutbuildingSlotDescription, ISetData<FirstAidCabinetSlotDescription>> OutbuildingFirstAidCabinets
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingFirstAidCabinets_003Ek__BackingField;
			}
		}

		public SetData<FirstAidCabinetSlotDescription> MainBuildingFirstAidCabinets
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingFirstAidCabinets_003Ek__BackingField;
			}
		}
	}
}
