using Godot;
using System; 
using cards;
using Health;
using System.ComponentModel;

public partial class Player
{
	[Export] public Card current_card;
	public float health;
	public int current_state; 

	// update current card with the next card if the current card is used
	public void Update_Current_Card(Card* next_card)
	{
		current_card = next_card; 
	}

	// update the current health of the player if hit
	public void Update_Health()
	{	
		// call heal and damage from health class
	}
}
