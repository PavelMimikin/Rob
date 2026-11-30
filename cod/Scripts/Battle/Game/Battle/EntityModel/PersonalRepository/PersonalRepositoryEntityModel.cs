using System.Runtime.CompilerServices;
using Models.Models.PersonalRepository;

namespace Game.Battle.EntityModel.PersonalRepository
{
	public class PersonalRepositoryEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly PersonalRepositoryModel _003CPersonalRepositoryModel_003Ek__BackingField;

		public PersonalRepositoryModel PersonalRepositoryModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPersonalRepositoryModel_003Ek__BackingField;
			}
		}

		public PersonalRepositoryEntityModel(int entityId, PersonalRepositoryModel model)
			: base(0)
		{
		}
	}
}
