using Godot;
using System;

public abstract partial class Enemy : CharacterBody2D
{
	[Export] public int MaxHealth=100;
	[Export] public int CurrentHealth=100;
	[Export] public int Damage=10;
	private bool _canBeHit = true;

	public override void _Ready()
	{
		AddToGroup("Enemy");
	}

	public override void _PhysicsProcess(double delta)
	{
		if(CurrentHealth<=0)Die();
	}
	public async void TakeDamage(int amount)
	{
		if(!_canBeHit)return;
		_canBeHit=false;
		CurrentHealth-=amount;
		GD.Print("Enemy hit! Health: " + CurrentHealth.ToString());
		await ToSignal(GetTree().CreateTimer(0.2),SceneTreeTimer.SignalName.Timeout);
		_canBeHit = true;
	}
	public void Die()
	{
		QueueFree();
	}

}
