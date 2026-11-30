using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Framework.Replication.PrimitiveSerializer;
using Models.References.DefenseBlock;

namespace Models.Data.DefenseBlock
{
	public abstract class DefenseBlockModuleSlotsData<T> : DictionaryData<DefenseBlockModuleSlotDescription, IPrimitiveData<T>> where T : class, IEnumItem
	{
		protected DefenseBlockModuleSlotsData(ReadOnlyEnum<DefenseBlockModuleSlotDescription> slots, ReadOnlyEnum<T> modules)
			: base(0, (IPrimitiveSerializer<DefenseBlockModuleSlotDescription>)null, (Func<DefenseBlockModuleSlotDescription, IPrimitiveData<T>>)null)
		{
		}
	}
}
