using Models.Models.PersonalRepository;

namespace Game.Battle.EntityModel.PersonalRepository;

public class PersonalRepositoryEntityModel : EntityModel
{
	public PersonalRepositoryModel PersonalRepositoryModel { get; }

	public PersonalRepositoryEntityModel(int entityId, PersonalRepositoryModel model)
		: base(0)
	{
	}
}
