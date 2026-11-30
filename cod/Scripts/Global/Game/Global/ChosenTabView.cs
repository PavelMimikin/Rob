using System;
using Game.Global.UI;

namespace Game.Global
{
	[Serializable]
	public class ChosenTabView<T>
	{
		private bool? _isActive;

		public T Tab { get; private set; }

		public ChosenCompositeButtonView Button { get; private set; }

		public void SetActive(bool value)
		{
		}
	}
}
