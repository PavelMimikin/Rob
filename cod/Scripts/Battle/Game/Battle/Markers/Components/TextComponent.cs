using JetBrains.Annotations;
using UnityEngine.Localization;

namespace Game.Battle.Markers.Components
{
	public sealed class TextComponent
	{
		[CanBeNull]
		public LocalizedString Value { get; set; }

		public TextComponent(LocalizedString value)
		{
		}
	}
}
