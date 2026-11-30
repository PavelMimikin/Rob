using System.Runtime.CompilerServices;
using Models.References.HideObject;

namespace Models.Models.HideObject
{
	public class HideObjectModel
	{
		private const int _emptyEntityId = -1;

		private int _entityId;

		[CompilerGenerated]
		private readonly LocationHideObjectDescription _003CDescription_003Ek__BackingField;

		public LocationHideObjectDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public HideObjectModel(LocationHideObjectDescription description)
		{
		}

		public void Set(int entityId)
		{
		}

		public void Unset()
		{
		}
	}
}
