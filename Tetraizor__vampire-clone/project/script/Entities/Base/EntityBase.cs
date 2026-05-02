using System.Collections.Generic;
using Godot;

namespace Tetraizor.Entities.Base;

public abstract partial class EntityBase : CharacterBody2D
{
    public int Health => _health;
    protected int _health = 100;

    [ExportGroup("Properties")]
    [Export] protected float _speed = 150.0f;

    public int MaxHealth => _maxHealth;
    [Export] protected int _maxHealth = 100;

    protected bool _isAlive = true;

    protected Vector2 _initialRendererScale = Vector2.One;

    [ExportGroup("Animation Paths")]
    [ExportSubgroup("One Shot")]
    [Export] protected string _animPathDamage = "parameters/MainController/damage/request";

    [ExportGroup("Node References")]
    [Export] protected AnimationTree _animationTree;
    [Export] protected Sprite2D _spriteRenderer;
    [Export] protected CollisionShape2D _collider;

    protected delegate void HealthChangeEventHandler(int health);
    protected event HealthChangeEventHandler HealthChangeEvent;

    protected delegate void DieEventHandler(int health);
    protected event DieEventHandler DieEvent;


    public override void _Ready()
    {
        base._Ready();

        if (_spriteRenderer == null)
            _spriteRenderer = GetNode<Sprite2D>("Renderer");

        if (_collider == null)
            _collider = GetNode<CollisionShape2D>("Collider");

        _initialRendererScale = _spriteRenderer.Scale;

        _health = _maxHealth;
    }

    public virtual bool TakeDamage(int damage)
    {
        if (!_isAlive) return false;

        _health -= damage;
        HealthChangeEvent?.Invoke(_health);

        _animationTree.Set(_animPathDamage, (int)AnimationNodeOneShot.OneShotRequest.Fire);

        if (_health < 0)
        {
            Die();
            return true;
        }

        return false;
    }

    public abstract void Die();
}