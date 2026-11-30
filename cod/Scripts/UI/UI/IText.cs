using UnityEngine.Localization;

namespace UI
{
	public interface IText
	{
		LocalizedString StringReference { get; }

		string GetLocalizedString();
	}
}
