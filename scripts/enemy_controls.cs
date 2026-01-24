using Godot;
using System;

public partial class enemy_controls : Control
{
    [Export] public Card current_card;
    [Export] public Card player_card;
	[Export] public Health health_bar;

    public int max_health = 20;
    public int current_state;

    public override void _Ready()
    {
        current_state = 0;
    }

    public override void _Process(double delta)
    {
        //if full health
        if (health_bar.health == health_bar.maxHealth)
        {
            current_state = 1; //attack   
        }
        else if (health_bar.health == (health_bar.maxHealth / 2))
        {
            if (current_card.id == 3)
            {
                
            }
        }
    }
}