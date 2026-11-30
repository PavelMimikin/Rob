using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.Utilities;

namespace Game
{
	[DisplayStringFormat("{IgnoreButton}+{button}")]
	public class ButtonWithIgnoreButtonModifier : InputBindingComposite<float>
	{
		[InputControl(layout = "Button")]
		public int modifier;

		[InputControl(layout = "Button")]
		public int button;

		public override float ReadValue(ref InputBindingCompositeContext context)
		{
			return 0f;
		}

		private bool ModifierIsPressed(ref InputBindingCompositeContext context)
		{
			return false;
		}

		public override float EvaluateMagnitude(ref InputBindingCompositeContext context)
		{
			return 0f;
		}

		public static void TryRegisterBindingComposite()
		{
		}

		static ButtonWithIgnoreButtonModifier()
		{
		}

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void Init()
		{
		}
	}
}
