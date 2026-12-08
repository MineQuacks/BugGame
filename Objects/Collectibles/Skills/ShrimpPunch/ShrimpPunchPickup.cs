using Godot;
using System;

public partial class ShrimpPunchPickup : Area2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (SaveDataManager.Instance.Data.UnlockedShrimpPunch == true)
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
		
		SaveDataManager.Instance.Data.UnlockedShrimpPunch=true;
		SaveDataManager.Instance.SaveGame();
		
		GD.Print("shrimp punch unlocked");
		QueueFree();
	}
}
