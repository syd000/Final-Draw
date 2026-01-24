using Godot;
using System; 
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
//need to connect health to player
public partial class Player : Node2D
{
	[Export] public Card current_card;
	[Export] public Card next_card;
	[Export] public Health health;
	public int current_state; 
	private bool defending = false;

	// player technically constructor 
	public override void _Ready()
	{
		current_state = 0; 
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
	public void attack(Health target, float points)
    {
		if (defending)
		{
			target.Damage(points/2);
		}
        target.Damage(points); //placeholder, replace with card types and values
    }
    public void defend()
    {
        defending = true;
    }
    public void heal(Health target, float points)
    {
        target.Heal(points);
    }
}
