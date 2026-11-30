using System;
using System.Runtime.CompilerServices;
using System.Text;
using UI;
using UnityEngine.Localization;

namespace Game.Global.ModalDialog.DoubleInfoPanel
{
	public class ModalInfoPanelModel : IEquatable<ModalInfoPanelModel>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public bool IsWarningPanelActive { get; set; }

		public LocalizedString Header { get; set; }

		public IText Text { get; set; }

		public ModalInfoPanelModel(bool IsWarningPanelActive, LocalizedString Header, IText Text)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(ModalInfoPanelModel left, ModalInfoPanelModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ModalInfoPanelModel left, ModalInfoPanelModel right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(ModalInfoPanelModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ModalInfoPanelModel([System.Runtime.CompilerServices.Nullable(1)] ModalInfoPanelModel original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out bool IsWarningPanelActive, out LocalizedString Header, out IText Text)
		{
			IsWarningPanelActive = default(bool);
			Header = null;
			Text = null;
		}
	}
}
