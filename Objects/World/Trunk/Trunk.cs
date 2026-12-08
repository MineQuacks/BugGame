using Godot;
using System;

public partial class Trunk : StaticBody2D
{
	public override void _Ready()
	{
		AddToGroup("Snakeable");
		base._Ready();
	}

}
