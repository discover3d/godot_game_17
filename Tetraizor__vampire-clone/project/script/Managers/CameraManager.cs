using Godot;
using System;
using System.ComponentModel.DataAnnotations;

using Tetraizor.Entities;

public partial class CameraManager : Camera2D
{
    [Export] private Player _player;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        GetTree().Root.SizeChanged += OnWindowSizeChanged;

        var size = GetTree().Root.Size;
        // float aspect = size.X / size.Y;
        float aspect = 16.0f / 9.0f;

        GetTree().Root.Size = new Vector2I((int)(size.Y * aspect), size.Y);
    }

    private void OnWindowSizeChanged()
    {
        GetTree().Root.Position = new Vector2I
        (
            DisplayServer.ScreenGetSize().X / 2 - GetTree().Root.Size.X / 2,
            DisplayServer.ScreenGetSize().Y / 2 - GetTree().Root.Size.Y / 2
        );
    }

    private static float LerpOvershoot(float from, float to, float weight, float overshoot)
    {
        float d = (to - from) * weight;

        if (Mathf.Abs(d) < 0.1f)
        {
            return to;
        }

        int sign = Mathf.Sign(d);
        float length = Mathf.Lerp(from, to + (overshoot * sign), weight);

        if (sign == 1.0f)
            length = Mathf.Min(length, to);
        else if (sign == -1.0f)
            length = Mathf.Max(length, to);

        return length;
    }

    static Vector2 LerpOvershoot(Vector2 from, Vector2 to, float weight, float overshoot)
    {
        return new Vector2
        (
            LerpOvershoot(from.X, to.X, weight, overshoot),
            LerpOvershoot(from.Y, to.Y, weight, overshoot)
        );
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _PhysicsProcess(double delta)
    {
        Vector2 playerPos = _player.GlobalPosition;
        Vector2 cameraPos = GlobalPosition;

        Vector2 lerp = LerpOvershoot(cameraPos, playerPos, .1f, 0.5f);

        GlobalPosition = lerp;
    }
}
