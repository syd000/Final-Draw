using Godot;
using System;
using System.Collections.Generic;
public partial class Game : Node
{
	private Health playerHealth;
	private Health enemyHealth;
	private Player player;
	private Enemy enemy;
	private HealthUI playerHealthUI;
	private HealthUI enemyHealthUI;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		player = GetNode<Player>("player");
		enemy = GetNode<Enemy>("enemy");
		playerHealth = GetChild<Health>(0); // health
		enemyHealth = GetChild<Health>(0);
		playerHealthUI = GetNode<HealthUI>("CanvasLayer/healthbarPlayer");
		enemyHealthUI = GetNode<HealthUI>("CanvasLayer/healthbarEnemy");

		playerHealthUI.updateHealth(playerHealth.currentHealth);
		enemyHealthUI.updateHealth(enemyHealth.currentHealth);
	}
	public override void _Process(double delta)
    {
		if (Input.IsActionJustPressed("attack"))
		{
			player.attack(enemyHealth, 1);
		} else if (Input.IsActionJustPressed("defend"))
		{
			player.defend();
		} else if (Input.IsActionJustPressed("heal"))
		{
			player.heal(playerHealth,1);
		}
		playerHealthUI.updateHealth(playerHealth.currentHealth);
		enemyHealthUI.updateHealth(enemyHealth.currentHealth);
    }
}
