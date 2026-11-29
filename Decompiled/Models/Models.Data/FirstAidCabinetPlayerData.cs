using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Set;
using Models.References.Builder;
using Models.References.FirstAidCabinet;

namespace Models.Data;

public class FirstAidCabinetPlayerData : CompositeData
{
	public DictionaryData<OutbuildingSlotDescription, ISetData<FirstAidCabinetSlotDescription>> OutbuildingFirstAidCabinets { get; }

	public SetData<FirstAidCabinetSlotDescription> MainBuildingFirstAidCabinets { get; }
}
