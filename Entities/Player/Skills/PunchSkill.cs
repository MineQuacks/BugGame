using Godot;
using System;
using System.Threading.Tasks;

public partial class PunchSkill : Area2D
{
	[Export] public int Damage = 20;
	[Export] public Vector2 Knockback = new Vector2(130,-140);
	[Export] public float StunTime = 0.2f;
	[Export] public float PunchDuration = 0.1f;
	[Export] public float PunchReload = 0.5f;
	[Export] public Vector2 BaseScale = new Vector2(1.5f,1f);
	[Export] public float Offset = 8f;
	private bool _canPunch = true;
	private int _facingDir = 1;
	private AnimatedSprite2D sprite;

	public override void _Ready()
	{
		Monitoring = false;
		Position = new Vector2(Offset,0);
		BodyEntered += _on_body_entered;
		sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		sprite.Visible = false;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (SaveDataManager.Instance.Data.UnlockedShrimpPunch)
		{
			float moveDir = Input.GetAxis("moveLeft","moveRight");
			if (moveDir!=0){
				_facingDir = Mathf.Sign(moveDir);
				if (_facingDir == 1){
					Position = new Vector2(Offset,0);
					Scale = BaseScale; 
				}else if (_facingDir == -1){
					Position = new Vector2(-Offset,0);
					Scale = new Vector2(-BaseScale.X,BaseScale.Y);
				}
			}
			if(Input.IsActionJustPressed("punch") && _canPunch)Punch();
		}
	}
	private async void Punch()
	{
		//starts punch
		_canPunch=false;
		Monitoring=true;
		sprite.Visible=true;
		GD.Print("punch");

		//stop punch
		await ToSignal(GetTree().CreateTimer(PunchDuration),SceneTreeTimer.SignalName.Timeout);
		Monitoring = false;
		sprite.Visible=false;
		
		//give punch again
		await ToSignal(GetTree().CreateTimer(PunchReload),SceneTreeTimer.SignalName.Timeout);
		_canPunch=true;
	}
	public void _on_body_entered(Node2D body)
	{
		if (body.IsInGroup("Enemy"))
		{
			Vector2 knock = Knockback;
			knock.X *= _facingDir;
			(body as Enemy).TakeDamage(Damage,knock,StunTime);
		}
	}

}
