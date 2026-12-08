using Godot;
using System;

public partial class DoubleJumpPickup : Area2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GD.Print($"DoubleJump _Ready -> UnlockedDoubleJump = {SaveDataManager.Instance.Data.UnlockedDoubleJump}");
		if (SaveDataManager.Instance.Data.UnlockedDoubleJump == true)
		{
			QueueFree();
		}
		BodyEntered += _on_body_entered;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	public void _on_body_entered(Node2D body)
	{
		if(!body.IsInGroup("Player"))return;
		
		SaveDataManager.Instance.Data.UnlockedDoubleJump=true;
		SaveDataManager.Instance.SaveGame();
		
		GD.Print("double jump unlocked");
		QueueFree();
	}
}
