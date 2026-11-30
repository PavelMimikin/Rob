using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global.ModalDialog.DataModels.PlaceholderModels;
using UnityEngine.Localization;

namespace Game.Global.ModalDialog.DataModels
{
	public class TextModel : IEquatable<TextModel>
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

		public LocalizedString LocalizedString { get; set; }

		public List<IPlaceholderModel> Placeholders { get; set; }

		public TextModel(LocalizedString LocalizedString, List<IPlaceholderModel> Placeholders = null)
		{
		}

		public void Apply()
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
		public static bool operator !=(TextModel left, TextModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(TextModel left, TextModel right)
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
		public virtual bool Equals(TextModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TextModel([System.Runtime.CompilerServices.Nullable(1)] TextModel original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString LocalizedString, out List<IPlaceholderModel> Placeholders)
		{
			LocalizedString = null;
			Placeholders = null;
		}
	}
}
