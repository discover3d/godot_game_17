using Godot;
using Tetraizor.Entities.Base;

namespace Tetraizor.Entities.Enemies;

public partial class Zombie : EnemyBase
{
    public override void _Ready()
    {
        base._Ready();
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        if (Input.IsActionJustPressed("ui_accept"))
        {
            _animationTree.Set("parameters/MainTree/Color/request", (int)AnimationNodeOneShot.OneShotRequest.Fire);
        }
    }
}