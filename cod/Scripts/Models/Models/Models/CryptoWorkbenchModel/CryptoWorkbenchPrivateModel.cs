using System.Runtime.CompilerServices;
using Models.Data.Settlement.CryptoWorkbench;

namespace Models.Models.CryptoWorkbenchModel
{
	public class CryptoWorkbenchPrivateModel
	{
		private CryptoWorkbenchDatabaseData _data;

		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public CryptoWorkbenchPrivateModel(int id, CryptoWorkbenchDatabaseData data)
		{
		}
	}
}
