using Godot;
using Microsoft.VisualBasic;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

// Cards Class: assigns id num to stats

public partial class Cards : Node2D
{
	public int id; // id for each card
	public float attack, defense; // attack and defense stats
	public float time_to_heal, defense_time = 2.0f; // cooldowns

	public bool card_used = false; // bool
	
	[Export] public Sprite2D sprite;

	[Export] public Texture2D backSprite;
	[Export] public Texture2D redSprite;
	[Export] public Texture2D blueSprite;
	[Export] public Texture2D greenSprite;
	
	public override void _Ready() // default
	{
		id = 1;
		//default change points
		attack = 1.0f;
		defense = 1.0f;
		time_to_heal = 1.0f;
	}

	public override void _Process(double delta)
	{
	}

	public void update_card(int card_id)
	{
		id = card_id;
	
		if (card_id == 1)
		{
			attack = 2.0f; 
			defense = 1.0f; // multiply by damage to be taken 
			time_to_heal = 3.0f;
			sprite.Texture = redSprite;
		}
		else if(card_id == 2)
		{
			attack = 1.0f; 
			defense = 0.0f; // multiply by damage to be taken
			time_to_heal = 4.0f;
			sprite.Texture = blueSprite;
		}
		else if(card_id == 3) //heal
		{
			attack = 0.5f; 
			defense = 0.5f; 
			time_to_heal = 2.0f;
			sprite.Texture = greenSprite;
		}
		else
		{
			// normal card
			attack = 1.0f; 
			defense = 1.0f;
			time_to_heal = 3.0f;
			sprite.Texture = backSprite;
		}
	}
}

// ENUM for Cards (use this to assign a card type = card_id)
enum Card_Type
{
	NORM = 0,
	ATK = 1, 
	DEF = 2, 
	HEAL = 3
};
