using Godot;
using Microsoft.VisualBasic;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

// Cards Class
// YAA

<<<<<<< HEAD
public partial class Card : Control
{
=======
/*public partial class Card{
>>>>>>> 86623c01cf6ecccf8e39e3f3d8943c6ef0c31dd0

	public int id;
	public float attack, defense; 
	public float time_to_heal, defense_time = 2.0f;

	public bool card_used = false; 

	public override void _Ready()
	{
		id = 1;
		attack = 1.0f;
		defense = 1.0f;
		time_to_heal = 1.0f;
	}

	public void update_card(int card_id)
	{
		id = card_id;
	
		if (card_id == 1)
		{
			attack = 2.0f; 
			defense = 1.0f; // multiply by damage to be taken 
			time_to_heal = 3.0f;
		}
		else if(card_id == 2)
		{
			attack = 1.0f; 
			defense = 0.0f; // multiply by damage to be taken
			time_to_heal = 4.0f;
		}
		else if(card_id == 3)
		{
			attack = 0.5f; 
			defense = 0.5f; 
			time_to_heal = 2.0f;
		}
		else
		{
			// normal card
			attack = 1.0f; 
			defense = 1.0f;
			time_to_heal = 3.0f;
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
};*/
