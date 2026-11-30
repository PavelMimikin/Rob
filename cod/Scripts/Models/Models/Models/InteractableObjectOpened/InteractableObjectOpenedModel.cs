using System.Collections.Generic;
using Framework.Replication.Data.Primitive;

namespace Models.Models.InteractableObjectOpened
{
	public class InteractableObjectOpenedModel
	{
		private readonly IPrimitiveData<bool> _data;

		private readonly HashSet<int> _interactingCharacters;

		public bool IsOpened
		{
			get
			{
				return false;
			}
		}

		public InteractableObjectOpenedModel(IPrimitiveData<bool> data)
		{
		}

		public bool ContainsInteractingCharacter(int entityId)
		{
			return false;
		}

		public void AddInteractingCharacter(int entityId)
		{
		}

		public void RemoveInteractingCharacter(int entityId)
		{
		}

		private void UpdateOpenedState()
		{
		}
	}
}
