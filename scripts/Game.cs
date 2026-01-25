using Godot;
using System;
using System.Collections.Generic;
using System.Net;

public partial class Game : Node
{
	public Health playerHealth;
	public Health enemyHealth;
	public CanvasLayer UI;
	public Player player;
	public Enemy enemy;
	public HealthUI playerHealthUI;
	public HealthUI enemyHealthUI;
	private Timer enemyTimer;
	private Timer healTimer;
	private Timer defenseTimer;
	public Cards playerCards;
	private int id;
	private Random rnd;
	
	public EndScreen endScreen;
	private bool gameEnded = false;
	
	// enemy turns red when player infliccts damage
	public Sprite2D enemySprite;
	private Color normalColor = Colors.White;
	private Color hitColor = Colors.Red;
	
	// animator
	private AnimationPlayer cardAnim;
	private AnimationPlayer deckAnim;
	private AnimationPlayer tempAnim;
	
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
		enemySprite = GetNode<Sprite2D>("Enemy/EnemySprite");

		enemyTimer = GetNode<Timer>("Timer");
		healTimer = new Timer();
		healTimer.OneShot = true;
		defenseTimer = new Timer();
		defenseTimer.WaitTime = 2; ///defense lock
		
		cardAnim = GetNode<AnimationPlayer>("Card/AnimationPlayer");
		deckAnim = GetNode<AnimationPlayer>("card_deck/AnimationPlayer");
		tempAnim = GetNode<AnimationPlayer>("card_deck/temp/AnimationPlayer2");
		
		endScreen = GetNode<EndScreen>("EndScreen");
		endScreen.Visible = false;

		AddChild(healTimer);
		AddChild(defenseTimer);

		playerCards = GetNode<Cards>("Card");

		playerHealth.HealthChanged += playerHealthUI.UpdateHealth;
		enemyHealth.HealthChanged += enemyHealthUI.UpdateHealth;

		enemyTimer.Timeout += timerAttack;	
		healTimer.Timeout += timerHeal;
		defenseTimer.Timeout += timerDefense;

		playerHealthUI.UpdateHealth(playerHealth.currentHealth, playerHealth.maxHealth);
		enemyHealthUI.UpdateHealth(enemyHealth.currentHealth, enemyHealth.maxHealth);
		
		id = rnd.Next(0,3);
		playerCards.update_card(id);	

	}
	public override void _Input(InputEvent e)
	{
		if (gameEnded)
		{return;}
		CheckGameEnd();

		id = rnd.Next(0,4);
		if (player.defending)
		{
		} else if (e.IsActionPressed("heal"))
		{
			startHeal();
		} else if (e.IsActionReleased("heal"))
		{
			stopHeal();
		} else if (e.IsActionPressed("attack"))
		{
			player.attack(enemyHealth, playerCards.attack);
			
			hitRed();
			
			playerCards.update_card(id);
			GD.Print("attacked ",playerCards.id);
		} else if (e.IsActionPressed("defend"))
		{
			defenseTimer.Start();
			player.defending = true; // fix defend
			enemy.debuff = playerCards.defense;
			GD.Print("defend",playerCards.id);
		}

	}
	public void startHeal()
	{
		if (healTimer.IsStopped())
		{
			healTimer.WaitTime = playerCards.time_to_heal;
			healTimer.Start();
			GD.Print("started healing timer");
		}
	}
	public void stopHeal()
	{
		if (!healTimer.IsStopped())
		{
			healTimer.Stop();
			GD.Print("stopped healing timer");
		}
	}
	private void timerAttack()
	{
		enemy.attack(playerHealth,1);
		enemyTimer.Start();
		GD.Print("Player Health: ",playerHealth.currentHealth);
		GD.Print("Enemy Health: ", enemyHealth.currentHealth);	
	}
	private void timerHeal()
	{
		player.heal(playerHealth,playerCards.time_to_heal);
		playerCards.update_card(id);
		GD.Print("healed",playerCards.id);
	}
	private void timerDefense()
	{
		player.defending = false;
		enemy.debuff= 1.0f;
		playerCards.update_card(id);
	} 
	
	public async void hitRed()
	{
		// enemy turns red when player infliccts damage
		cardAnim.Play("attack");
		await ToSignal(cardAnim, AnimationPlayer.SignalName.AnimationFinished);
		cardAnim.Play("card_to_be_used");
		tempAnim.Play("card_used");
		await ToSignal(tempAnim, AnimationPlayer.SignalName.AnimationFinished);
		deckAnim.Play("flip");
		await ToSignal(deckAnim, AnimationPlayer.SignalName.AnimationFinished);
		await ToSignal(cardAnim, AnimationPlayer.SignalName.AnimationFinished);
		
		enemySprite.Modulate = hitColor;
		await ToSignal(GetTree().CreateTimer(0.15f), "timeout");
		enemySprite.Modulate = normalColor;
		cardAnim.Play("float");
	}
	private void CheckGameEnd()
	{
		if (gameEnded)
			return;

		if (playerHealth.currentHealth <= 0)
		{
			EndGame(false); // player lost
		}
		else if (enemyHealth.currentHealth <= 0)
		{
			EndGame(true); // player won
		}
	}
	private void EndGame(bool playerWon)
	{
		gameEnded = true;

		// Stop timers
		enemyTimer.Stop();
		healTimer.Stop();
		defenseTimer.Stop();

		// Disable input
		SetProcessInput(false);

		// Show end screen
		endScreen.ShowEndScreen(playerWon);
		
		var backButton = endScreen.GetNodeOrNull<Button>("Back");
		backButton?.GrabFocus();
	}


}
