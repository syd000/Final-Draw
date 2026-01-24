using Godot;
using System;
using System.Collections.Generic;
public partial class Game : Node
{
	private Health playerHealth;
	private Health enemyHealth;
	private HealthUI playerHealthUI;
	private HealthUI enemyHealthUI;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		playerHealth = GetNode<Health>("player/Health");
		enemyHealth = GetNode<Health>("enemy/Health");
		playerHealthUI = GetNode<HealthUI>("CanvasLayer/healthbarPlayer");
		enemyHealthUI = GetNode<HealthUI>("CanvasLayer/healthbarEnemy");

		playerHealthUI.updateHealth(playerHealth.currentHealth);
		enemyHealthUI.updateHealth(enemyHealth.currentHealth);
	}
}
