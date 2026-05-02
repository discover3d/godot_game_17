using Godot;
using System;

using Tetraizor.Entities;
using Tetraizor.Entities.Base;

namespace Tetraizor.Managers;

public partial class EnemyManager : Node
{
    [Export] public PackedScene[] enemyList;

    private Random _rand = new();

    private Player _player;

    private float _spawnRate = 5.0f;

    public override void _Ready()
    {
        _player = GetTree().Root.FindChild("Player", recursive: true, owned: false) as Player;

        if (_player != null)
            GD.Print($"Found {_player.Name} as Player!");
        else
            GD.Print("Player not found!");

        Timer timer = new Timer();
        timer.WaitTime = 1 / _spawnRate;
        timer.Timeout += OnTimerFinished;

        AddChild(timer);

        timer.Start();

        GD.Print(timer.TimeLeft);
    }

    private void OnTimerFinished()
    {
        SpawnEnemy();
    }

    public void SpawnEnemy()
    {
        var enemy = enemyList[_rand.Next(0, enemyList.Length)].Instantiate() as EnemyBase;

        enemy.Position = _player.Position + new Vector2(_rand.Next(-400, 400), _rand.Next(-600, 600));
        enemy.Setup(_player);

        GetParent().AddChild(enemy);
    }

    public override void _Process(double delta)
    {
        if (Input.IsKeyPressed(Key.Key1))
            SpawnEnemy();
    }
}
