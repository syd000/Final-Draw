using Godot;
using System;
using System.ComponentModel.DataAnnotations;

public partial class Enemy_Controls
{
    [Export] public Card current_card;
	[Export] public Health health;
    public int current_state;

    public override void _Ready()
    {
        current_state = 0;
    }

    public override void _Process()
    {
        
    }
}