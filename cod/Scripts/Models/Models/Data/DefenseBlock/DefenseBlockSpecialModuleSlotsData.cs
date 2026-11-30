using Framework.Replication.Enum;
using Models.References.DefenseBlock;

namespace Models.Data.DefenseBlock
{
	public class DefenseBlockSpecialModuleSlotsData : DefenseBlockModuleSlotsData<DefenseBlockSpecialModuleDescription>
	{
		public DefenseBlockSpecialModuleSlotsData()
			: base((ReadOnlyEnum<DefenseBlockModuleSlotDescription>)null, (ReadOnlyEnum<DefenseBlockSpecialModuleDescription>)null)
		{
		}
	}
}
