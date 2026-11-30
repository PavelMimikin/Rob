using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References;

namespace Models.Models.SafeClosePanel
{
	public class SafeClosePanelModel
	{
		private readonly IPrimitiveData<bool> _isInProcess;

		private readonly HashSet<int> _initiators;

		[CompilerGenerated]
		private readonly SafeClosePanelDescription _003CDescription_003Ek__BackingField;

		public SafeClosePanelDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public bool IsInProcess
		{
			get
			{
				return false;
			}
		}

		public SafeClosePanelModel(SafeClosePanelData data, SafeClosePanelDescription description)
		{
		}

		public void Start(int initiator)
		{
		}

		public void Interrupt(int initiator)
		{
		}

		public void Finish()
		{
		}

		public void Reset()
		{
		}
	}
}
