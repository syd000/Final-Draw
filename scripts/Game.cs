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
	public Timer enemyTimer;
	public Cards playerCards;
	private int id;
	private Random rnd;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		rnd = new Random(); // random number for cards
		player = GetNode<Player>("Player");
		enemy = GetNode<Enemy>("Enemy");
		playerHealth = player.GetNode<Health>("Health");
		enemyHealth = enemy.GetNode<Health>("Health");
		UI = GetNode<CanvasLayer>("ui_healthbar");
		playerHealthUI = UI.GetNode<HealthUI>("PlayerUI/healthbar");
		enemyHealthUI = UI.GetNode<HealthUI>("EnemyUI/healthbar");

		enemyTimer = GetNode<Timer>("Timer");

		playerCards = GetNode<Cards>("Card");

		playerHealth.HealthChanged += playerHealthUI.UpdateHealth;
    	enemyHealth.HealthChanged += enemyHealthUI.UpdateHealth;

		enemyTimer.Timeout += timerAttack;	

		playerHealthUI.UpdateHealth(playerHealth.currentHealth, playerHealth.maxHealth);
		enemyHealthUI.UpdateHealth(enemyHealth.currentHealth, enemyHealth.maxHealth);	
	}
	public override void _Process(double delta)
    {
		id = rnd.Next(0,4);
		if (Input.IsActionJustPressed("attack"))
		{
			player.attack(enemyHealth, 1);
			playerCards.update_card(id);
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
	public void timerAttack()
	{
		enemy.attack(playerHealth,1);
		enemyTimer.Start();
	}
}
