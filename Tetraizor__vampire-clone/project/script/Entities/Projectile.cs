using Godot;
using Tetraizor.Entities.Base;

public partial class Projectile : RigidBody2D
{
    private float _speed = 500;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    public void OnBodyEntered(Node body)
    {
        if (body is EnemyBase enemy)
        {
            enemy.TakeDamage(40);
            QueueFree();
        }
    }

    public void SetProperties(float rotation, Vector2 position)
    {
        Position = position;

        RotationDegrees = rotation;
        LinearVelocity = Transform.X * _speed;

        var timer = new Timer
        {
            Autostart = true,
            WaitTime = 5
        };

        timer.Timeout += () => { QueueFree(); };

        this.AddChild(timer);
    }
}
