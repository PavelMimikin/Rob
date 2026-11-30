namespace Game.Battle.Entities.BattleCharacter.Views
{
	public interface IVelocityAnimationView
	{
		float VelocityChangeSpeed { get; }

		float VelocityChangeAcceleration { get; }

		float VelocitySmoothTime { get; }

		void ApplyVelocity(float speed, float vx, float vy);
	}
}
