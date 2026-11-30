using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.References.SecurityPanel;

namespace Models.Models.SecurityPanel
{
	public class SecurityPanelModel
	{
		private readonly IPrimitiveData<bool> _isHacked;

		[CompilerGenerated]
		private readonly LocationPanelDescription _003CDescription_003Ek__BackingField;

		public LocationPanelDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public bool IsHacked
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public SecurityPanelModel(IPrimitiveData<bool> isHacked, LocationPanelDescription description)
		{
		}
	}
}
