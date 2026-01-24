using Godot;
using System;
using System.Collections.Generic;
public partial class Game : Node
{
	public Health playerHealth;
	public Health enemyHealth;
	public CanvasLayer UI;
	public Player player;
	public Enemy enemy;
	public HealthUI playerHealthUI;
	public HealthUI enemyHealthUI;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		player = GetNode<Player>("player");
		enemy = GetNode<Enemy>("enemy");
		playerHealth = player.GetNode<Health>("Health");
		enemyHealth = enemy.GetNode<Health>("Health");
		UI = GetNode<CanvasLayer>("CanvasLayer");
		playerHealthUI = UI.GetNode<HealthUI>("healthbarPlayer");
		enemyHealthUI = UI.GetNode<HealthUI>("healthbarEnemy");

		playerHealth.HealthChanged += playerHealthUI.UpdateHealth;
    	enemyHealth.HealthChanged += enemyHealthUI.UpdateHealth;

		playerHealthUI.UpdateHealth(playerHealth.currentHealth);
		enemyHealthUI.UpdateHealth(enemyHealth.currentHealth);

		
	}
	public override void _Process(double delta)
    {
		if (Input.IsActionJustPressed("attack"))
		{
			player.attack(enemyHealth, 1);
			GD.Print("attacked");
		} else if (Input.IsActionJustPressed("defend"))
		{
			player.defend();
			GD.Print("defend");
		} else if (Input.IsActionJustPressed("heal"))
		{
			player.heal(playerHealth,1);
			GD.Print("heal");
		}

    }
}
