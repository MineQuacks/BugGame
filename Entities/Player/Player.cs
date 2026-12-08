using Godot;
using System;

public partial class Player : CharacterBody2D
{
	public const float Speed = 300.0f;
	public const float JumpVelocity = -400.0f;
	[Export]public int MaxHealth=100;
	public int currentHealth=100;
	private bool _canBeHit = true;
	public bool doubleJumpAvailable = true;
	public bool canMove = true;
	public override void _Ready()
	{
		AddToGroup("Player");
		GetNode<Area2D>("HurtBox").BodyEntered += _on_hurt_box_body_entered;
	}


	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (canMove && Input.IsActionJustPressed("jump")){
			if (IsOnFloor()){
				velocity.Y = JumpVelocity;
				doubleJumpAvailable = true;
			}else if(SaveDataManager.Instance.Data.UnlockedDoubleJump && doubleJumpAvailable){
				velocity.Y = JumpVelocity;
				doubleJumpAvailable = false;
			}
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		float direction = Input.GetAxis("moveLeft", "moveRight");
		if(!canMove)direction=0;
		if (direction != 0)
		{
			velocity.X = direction * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
	public async void GetDamage(int damage)
	{
		if(!_canBeHit)return;
		_canBeHit=false;
		currentHealth -= damage;
		GD.Print("Player health: " + currentHealth);
		await ToSignal(GetTree().CreateTimer(0.2),SceneTreeTimer.SignalName.Timeout);
		_canBeHit = true;
	}
	public void _on_hurt_box_body_entered(Node2D body)
	{
		GD.Print("entered");
		if (body.IsInGroup("Enemy"))
		{
			GetDamage((body as Enemy).Damage);
		}
	}
}
