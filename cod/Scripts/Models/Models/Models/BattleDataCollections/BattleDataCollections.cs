using System.Runtime.CompilerServices;
using Models.Models.DataCollection;

namespace Models.Models.BattleDataCollections
{
	public class BattleDataCollections : IBattleDataCollections
	{
		[CompilerGenerated]
		private readonly IDataCollection _003CPlayers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDataCollection _003CPlayerCharacters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDataCollection _003CEntities_003Ek__BackingField;

		public IDataCollection Players
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayers_003Ek__BackingField;
			}
		}

		public IDataCollection PlayerCharacters
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerCharacters_003Ek__BackingField;
			}
		}

		public IDataCollection Entities
		{
			[CompilerGenerated]
			get
			{
				return _003CEntities_003Ek__BackingField;
			}
		}
	}
}
