using Godot;
using System;
using System.Threading.Tasks;

public partial class SnakeSkill : Area2D
{
	[Export] public float SnakeDuration = 0.1f;
	[Export] public float SnakeReload = 0.5f;
	[Export] public Vector2 BaseScale = new Vector2(1.13f,0.7f);
	[Export] public float Offset = 8f;
	private bool _canSnake = true;
	private int _facingDir = 1;
	private AnimatedSprite2D sprite;

	[Export] public float PullSpeed = 650.0f;
	[Export] public float LaunchSpeed = 480.0f;
	[Export] public float UpBoost = -180.0f; 
	[Export] public float ArrivalDistance = 20.0f;  

	private bool _isPulling = false;
	private float _pullTimer = 0.0f;
	private float _launchTimer = 0.0f;
	private float _launchMult=1f;
	private Vector2 _grappleTarget;
	private Vector2 _grappleDir;

	private Player _player;


	public override void _Ready()
	{
		Monitoring = false;
		Position = new Vector2(Offset,0);
		BodyEntered += _on_body_entered;
		sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		sprite.Visible = false;
		_player = GetParent<Player>();
	}

	public override void _PhysicsProcess(double delta)
	{
		if (SaveDataManager.Instance.Data.UnlockedSnake)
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
			if(Input.IsActionJustPressed("snake") && _canSnake)Snake();
		}

		//Pulling to trunk
		if (_isPulling)
		{
			_pullTimer -= (float)delta;
			Vector2 toTarget = GlobalPosition.DirectionTo(_grappleTarget);
			_player.Velocity = toTarget * PullSpeed;
			_player.MoveAndSlide();

			// if reached trunk go other side
			if (GlobalPosition.DistanceTo(_grappleTarget) <= ArrivalDistance || _pullTimer <= 0)
			{
				_isPulling = false;
				_launchTimer = 0.2f;
			}
		}

		// Laucnhing other side
		if (_launchTimer > 0){
			_launchTimer -= (float)delta;
			Vector2 launchVel =  _grappleDir * (LaunchSpeed * _launchMult);
			//launchVel.Y = Mathf.Min(launchVel.Y, UpBoost);
			launchVel.Y = UpBoost;
			//_player.Velocity = new Vector2(Mathf.MoveToward(_player.Velocity.X, 0, (float)delta),_player.Velocity.Y);
			_player.Velocity = launchVel;
			_player.MoveAndSlide();
			_canSnake=true;
			if (_launchTimer <= 0){ 
				_player.canMove = true;
				_player.doubleJumpAvailable = true;
			}
		}
	}
	private async void Snake()
	{
		//starts snake
		_canSnake=false;
		Monitoring=true;
		sprite.Visible=true;
		GD.Print("snake");

		//stop snake
		await ToSignal(GetTree().CreateTimer(SnakeDuration),SceneTreeTimer.SignalName.Timeout);
		Monitoring = false;
		sprite.Visible=false;
		
		//give snake again
		await ToSignal(GetTree().CreateTimer(SnakeReload),SceneTreeTimer.SignalName.Timeout);
		_canSnake=true;
	}
	public void _on_body_entered(Node2D body)
	{
		if (body.IsInGroup("Snakeable"))
		{
			GD.Print("Snaked!!!");
			Launch(body.Position);
			_canSnake=false;
			_player.canMove = false;
		}
	}


	public void Launch(Vector2 targetGlobalPos, float multiplier = 1.0f)
	{
		_grappleTarget = targetGlobalPos;
		_grappleDir = GlobalPosition.DirectionTo(targetGlobalPos);
		_launchMult = multiplier;
		_isPulling = true;
		_pullTimer = 0.4f;
	}
}
