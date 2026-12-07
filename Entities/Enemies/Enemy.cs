using Godot;
using System;


public abstract partial class Enemy : CharacterBody2D
{
	[Export] public int MaxHealth=100;
	[Export] public int CurrentHealth=100;
	[Export] public int Damage=10;
	[Export] public float KnockbackResistance=1;
	[Export] public float KnockbackTimer=-1.0f;

	private bool _canBeHit = true;

	public override void _Ready()
	{
		AddToGroup("Enemy");
	}

	public override void _PhysicsProcess(double delta)
	{
		
	}
	public async void TakeDamage(int amount, Godot.Vector2 knockback, float stunTime)
	{
		if(!_canBeHit)return;
		_canBeHit=false;
		CurrentHealth-=amount;
		KnockbackTimer=stunTime;
		GD.Print("Enemy hit! Health: " + CurrentHealth.ToString());
		Velocity = knockback;
		await ToSignal(GetTree().CreateTimer(0.2),SceneTreeTimer.SignalName.Timeout);
		_canBeHit = true;
	}
	/// <summary>
	/// Handles the knockback, returns true if it's still finishing, false if no knockback is being managed
	/// </summary>
	/// <param name="delta"></param>
	/// <returns></returns>
	protected bool HandleKnockback(double delta)
	{
		if (KnockbackTimer <= 0.0) return false;

		KnockbackTimer -= (float)delta;

		Vector2 velocity = Velocity;

		/*if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}*/

		// Smoothly slow down the horizontal launch
		velocity.X = Mathf.MoveToward(velocity.X, 0, (float)delta);
		velocity.Y = Mathf.MoveToward(velocity.Y, 0, (float)delta);
		GD.Print(Velocity);
		MoveAndSlide();
		return true;
	}
	public void Die()
	{
		QueueFree();
	}

}
