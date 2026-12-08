using Godot;
using System;

public partial class Crab : Enemy
{
	[Export] public float Speed = 20.0f;
	private int dir = 1;
	private float _wallTimer=0;
	public override void _Ready()
	{
		base._Ready();
	}

	public override void _PhysicsProcess(double delta)
	{
		if(_wallTimer>0)_wallTimer-=(float)delta;
		if(CurrentHealth<=0)Die();
		if(HandleKnockback(delta))return;
		base._PhysicsProcess(delta);
		Vector2 newVelocity = Velocity;
		if (!IsOnFloor())
		{
			newVelocity += GetGravity() * (float)delta;
		}
		newVelocity.X = Speed*dir;
		if (_wallTimer <= 0 &&IsOnWall()){
			_wallTimer=1.0f;
			dir*=-1;
		}
		Velocity = newVelocity;
		MoveAndSlide();
	}

}
