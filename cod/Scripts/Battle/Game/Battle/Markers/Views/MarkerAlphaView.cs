using UnityEngine;

namespace Game.Battle.Markers.Views
{
	public abstract class MarkerAlphaView : MonoBehaviour
	{
		[Tooltip("Нужно ли учесть начальную настройку Alpha из редактора. Так, например, элемент с Alpha = 0.5 из редактора будет иметь это значение при установке Alpha = 1 из кода.")]
		[SerializeField]
		protected bool _isInitialAlphaConsidered;

		public float Alpha { get; protected set; }

		public abstract void SetAlpha(float value);
	}
}
