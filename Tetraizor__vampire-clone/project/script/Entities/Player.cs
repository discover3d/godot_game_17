using Godot;
using Tetraizor.Entities.Base;

namespace Tetraizor.Entities;

public partial class Player : EntityBase
{
    private float _projectilePerSecond = 10.0f;
    private float _timer = 0;
    private PackedScene ProjectileScene = (PackedScene)ResourceLoader.Load("res://prefab/projectile/fire.tscn");

    private Vector2 _lookDirection = Vector2.Right;

    public bool IsInvincible => _isInvincible;
    private bool _isInvincible = false;

    [Export] protected string _animPathInvincibility = "parameters/MainTree/Color/request";

    public override void _Ready()
    {
        base._Ready();
    }

    public override void _Process(double dDelta)
    {
        base._Process(dDelta);

        float delta = (float)dDelta;

        if (_timer < 0)
        {
            ShootProjectile();
            _timer = 1.0f / _projectilePerSecond;
        }
        else
        {
            _timer -= delta;
        }

        Vector2 mousePos = GetGlobalMousePosition();
        _lookDirection = (mousePos - Position).Normalized();

        QueueRedraw();

        if (Input.IsActionJustPressed("ui_accept"))
        {
            TakeDamage(10);
        }
    }

    public override void _Draw()
    {
        base._Draw();
        DrawLine(Vector2.Zero, _lookDirection * 100.0f, Colors.Red, width: 4.0f);
    }

    public void ShootProjectile()
    {
        var projectile = ProjectileScene.Instantiate() as Projectile;

        projectile.SetProperties(Mathf.RadToDeg(_lookDirection.Angle()) + (float)GD.RandRange(-5.0f, 5.0f), Position + _lookDirection * 32.0f);

        GetParent().AddChild(projectile);
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        Vector2 moveDir = Input.GetVector("player_left", "player_right", "player_up", "player_down");
        if (moveDir != Vector2.Zero)
        {
            velocity = moveDir * _speed;
        }
        else
        {
            velocity.X = Mathf.MoveToward(Velocity.X, 0, _speed);
            velocity.Y = Mathf.MoveToward(Velocity.Y, 0, _speed);
        }

        _animationTree.Set("parameters/MainController/Movement/blend_position", moveDir.Length());

        Velocity = velocity;
        MoveAndSlide();
    }

    public override bool TakeDamage(int damage)
    {
        if (_isInvincible)
            return false;

        bool isDead = base.TakeDamage(damage);

        if (!isDead) SetInvincible(2.0f);

        GD.PrintRich($"[color=red][shake rate=20.0 level=5 connected=1]Took {damage} damage![/shake][/color] Remaining health: {_health}.");

        return isDead;
    }

    public async void SetInvincible(float time)
    {
        _isInvincible = true;

        _animationTree.Set(_animPathInvincibility, (int)AnimationNodeOneShot.OneShotRequest.Fire);

        await ToSignal(GetTree().CreateTimer(time), "timeout");

        _animationTree.Set(_animPathInvincibility, (int)AnimationNodeOneShot.OneShotRequest.FadeOut);

        _isInvincible = false;
    }

    public override void Die()
    {
        QueueFree();
    }

}
