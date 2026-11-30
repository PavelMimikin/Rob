using System;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.References;

namespace Models.Data.Marks
{
	public class MarksData<T> : ReferenceMapData<MarkDescription, T> where T : MarkData
	{
		public MarksData(Func<T> build)
			: base((IEnum<MarkDescription>)null, (Func<MarkDescription, T>)null)
		{
		}
	}
}
