using Framework.Replication.Data.Primitive;

namespace Models.Models.CharacterHideObjectState;

public class CharacterHideObjectStateModel : ICharacterHiddenStateModel
{
	private readonly IPrimitiveData<int> _hideObjectEntityIdData;

	public int HideObjectEntityId => 0;

	public bool IsHidden => false;

	public CharacterHideObjectStateModel(IPrimitiveData<int> hideObjectEntityIdData)
	{
	}

	public void Hide(int entityId)
	{
	}

	public void Leave()
	{
	}

	private void SetEntityId(int entityId)
	{
	}
}
