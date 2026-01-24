using Godot;
using System; 
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
//need to connect health to player
public partial class Player : Control
{
	[Export] public Card current_card;
	[Export] public Card next_card;
	[Export] public Health health;
	public int current_state; 

	// player technically constructor 
	public override void _Ready()
	{
		// health = 8;
		current_state = 0; 
	}

    public override void _Process(double delta)
    {
    
    }


	// update current card with the next card if the current card is used
	public void Update_Current_Card(Card next_card)
	{
		current_card = next_card; 
	}

	// update the current health of the player if hit
	public void Update_Health()
	{	
		// call heal and damage from health class
	}
}
