using System.Threading.Tasks;
using Godot;

namespace Tetraizor.Entities.Base;

public abstract partial class EnemyBase : EntityBase
{
    #region Properties

    [Export] protected int _meleeDamage = 20;
    [Export] protected float _meleeCooldown = .2f;

    [Export] protected string _animPathIsDead = "parameters/conditions/is_dead";

    [Export] protected bool _turnToPlayer = true;
    protected bool _canMelee = true;

    #endregion

    #region References

    protected Player _player;

    #endregion

    public void Setup(Player player)
    {
        _player = player;
    }

    protected void OnCollidedWithPlayer()
    {
        if (!_canMelee) return;
        _canMelee = false;

        GD.Print("Collided with player");

        new Task(async () =>
        {
            await Task.Delay((int)(_meleeCooldown * 1000));
            _canMelee = true;
            GD.Print("Can hit again.");
        }).Start();

        GD.Print("Player took damage");

        _player.TakeDamage(_meleeDamage);
    }

    public override void Die()
    {
        if (!_isAlive) return;

        _collider.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);

        _isAlive = false;
        DieAsync();
    }

    private async void DieAsync()
    {
        _animationTree.Set(_animPathIsDead, true);
        await Task.Delay(1000);
        QueueFree();
    }

    public override void _PhysicsProcess(double dDelta)
    {
        base._PhysicsProcess(dDelta);

        float delta = (float)dDelta;

        if (_isAlive)
        {
            Vector2 moveDir = (_player.Position - Position).Normalized();

            if (_turnToPlayer)
                _spriteRenderer.Scale = new Vector2(moveDir.X >= 0 ? _initialRendererScale.X : -_initialRendererScale.X, _initialRendererScale.Y);

            var collidedObject = MoveAndCollide(moveDir * _speed * delta);

            if (collidedObject != null && collidedObject.GetCollider() is Player player)
                OnCollidedWithPlayer();
        }
    }
}