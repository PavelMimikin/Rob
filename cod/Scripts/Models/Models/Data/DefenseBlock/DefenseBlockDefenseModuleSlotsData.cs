using Framework.Replication.Enum;
using Models.References.DefenseBlock;

namespace Models.Data.DefenseBlock
{
	public class DefenseBlockDefenseModuleSlotsData : DefenseBlockModuleSlotsData<DefenseBlockDefenseModuleDescription>
	{
		public DefenseBlockDefenseModuleSlotsData()
			: base((ReadOnlyEnum<DefenseBlockModuleSlotDescription>)null, (ReadOnlyEnum<DefenseBlockDefenseModuleDescription>)null)
		{
		}
	}
}
