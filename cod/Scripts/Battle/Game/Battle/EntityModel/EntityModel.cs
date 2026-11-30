using System.Runtime.CompilerServices;

namespace Game.Battle.EntityModel
{
	public abstract class EntityModel : IEntityModel
	{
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

		protected EntityModel(int id)
		{
		}
	}
}
