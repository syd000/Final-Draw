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
	public Player enemy;
	public EnemyAI enemyAI;
	public HealthUI playerHealthUI;
	public HealthUI enemyHealthUI;
	
	private Timer healTimer;
	private Timer defenseTimer;
	private Timer enemyHealTimer;
	private Timer enemyDefenseTimer;
	public Cards playerCards;
	public Cards playerNextCards;
	public Cards enemyCards;
	public int playerID, enemyID, playerNextID;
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
		enemy = GetNode<Player>("Enemy");
		enemyAI = enemy.GetNode<EnemyAI>("EnemyAI");

		playerHealth = player.GetNode<Health>("Health");
		enemyHealth = enemy.GetNode<Health>("Health");
		UI = GetNode<CanvasLayer>("ui_healthbar");
		playerHealthUI = UI.GetNode<HealthUI>("PlayerUI/healthbar");
		enemyHealthUI = UI.GetNode<HealthUI>("EnemyUI/healthbar");
		enemySprite = GetNode<Sprite2D>("Enemy/EnemySprite");

		healTimer = new Timer();
		healTimer.OneShot = true;
		defenseTimer = new Timer();
		defenseTimer.OneShot = true;
		defenseTimer.WaitTime = 2; ///defense lock
		enemyHealTimer = new Timer();
		enemyHealTimer.OneShot = true;
		enemyDefenseTimer = new Timer();
		enemyDefenseTimer.WaitTime = 2; ///defense lock
		enemyDefenseTimer.OneShot = true;

		
		cardAnim = GetNode<AnimationPlayer>("Card/AnimationPlayer");
		deckAnim = GetNode<AnimationPlayer>("card_deck/AnimationPlayer");
		tempAnim = GetNode<AnimationPlayer>("card_deck/temp/AnimationPlayer2");
		
		endScreen = GetNode<EndScreen>("EndScreen");
		endScreen.Visible = false;

		AddChild(healTimer);
		AddChild(defenseTimer);
		AddChild(enemyHealTimer);
		AddChild(enemyDefenseTimer);

		playerCards = GetNode<Cards>("Card");
		playerNextCards = GetNode<Cards>("card_deck");
		//enemy cards
		enemyCards = GetNode<Cards>("CardEnemy");

		playerHealth.HealthChanged += playerHealthUI.UpdateHealth;
		enemyHealth.HealthChanged += enemyHealthUI.UpdateHealth;

		 
		enemyAI.Attack += doAttackEnemy;
		enemyAI.Heal += doHealTimer;
		enemyAI.Defend += doDefenseTimer;
		enemyHealTimer.Timeout += doHealEnemy;
		enemyDefenseTimer.Timeout += doDefenseEnemy;

		healTimer.Timeout += doHealPlayer;
		defenseTimer.Timeout += doDefensePlayer;

		playerHealthUI.UpdateHealth(playerHealth.currentHealth, playerHealth.maxHealth);
		enemyHealthUI.UpdateHealth(enemyHealth.currentHealth, enemyHealth.maxHealth);
		
		playerID = rnd.Next(0,4);
		playerNextID = rnd.Next(0,4);
		enemyID = rnd.Next(0,4);

		playerCards.update_card(playerID);
		playerNextCards.update_card(playerNextID);	
		enemyCards.update_card(enemyID);

	}


private void advanceCards(Cards card)
{
    if(card.Name == "Card")
    {
		int oldDeckCard = playerNextID;
        playerNextID = rnd.Next(0, 4);
        playerNextCards.update_card(playerNextID);
        GD.Print("Deck card updated to ID: ", playerNextID);
		playerID = oldDeckCard;
        playerCards.update_card(playerID);
        GD.Print("Hand card updated to ID: ", playerID);
    }
    else
    {
        enemyID = rnd.Next(0, 4);
        enemyCards.update_card(enemyID);
    }
}
	public override void _Input(InputEvent e)
	{
		if (gameEnded)
		{return;}
		CheckGameEnd();


		if (player.defending)
		{
			return;
		} else if (e.IsActionPressed("heal"))
		{
			startHeal(healTimer, playerCards);
		} else if (e.IsActionReleased("heal"))
		{
			stopHeal();
		} else if (e.IsActionPressed("attack"))
		{
			Attack(player,enemyHealth,playerCards,playerID);
			hitRed(); //animation
			

		} else if (e.IsActionPressed("defend"))
		{
			defenseTimer.Start();
			player.defending = true; // fix defend
			enemy.debuff = playerCards.defense;
		}

	}
	public void startHeal(Timer timer, Cards cards)
	{
		if (timer.IsStopped())
		{
			timer.WaitTime = cards.time_to_heal;
			timer.Start();
		}
	}
	public void stopHeal()
	{
		if (!healTimer.IsStopped())
		{
			healTimer.Stop();
		}
	}
	private void doAttackEnemy()
	{

		Attack(enemy,playerHealth,enemyCards,enemyID);
		
	
	}
	private void doHealEnemy()
	{
		Heal(enemy,enemyHealth,enemyCards,enemyID);
		enemyID = rnd.Next(0,4);
	}
	private void doDefenseEnemy()
	{
		Defense(enemy,player,enemyCards,enemyID);
		enemyID = rnd.Next(0,4);
	}
	private void doHealPlayer()
	{
		Heal(player,playerHealth,playerCards,playerID);
	}
	private void doDefensePlayer()
	{
		Defense(player,enemy,playerCards,playerID);

	}
	private void doHealTimer()
	{
		startHeal(enemyHealTimer,enemyCards);
	}
	private void doDefenseTimer()
	{
		enemyDefenseTimer.Start();
		enemy.defending = true; // fix defend
		player.debuff = enemyCards.defense;
	}

	private void Attack(Player thrower, Health reciever, Cards cards, int id)
	{
		thrower.attack(reciever, cards.attack);
		
		GD.Print(thrower.Name,": ATTACKS");
	}
	private void Heal(Player thrower, Health reciever, Cards cards, int id)
	{
		thrower.heal(reciever,1);
		advanceCards(cards);
		GD.Print(thrower.Name,": HEALS");
	}
	private void Defense(Player thrower, Player reciever, Cards cards, int id)
	{
		thrower.defending = false;
		reciever.debuff= 1.0f;

		advanceCards(cards);
		GD.Print(thrower.Name,": DEFENDS");
	} 
	
	public async void hitRed()
	{
		// enemy turns red when player inflicts damage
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
		advanceCards(playerCards);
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
