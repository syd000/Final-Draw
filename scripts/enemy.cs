using Godot;
using System;

public partial class Enemy : Node2D
{
    // [Export] public Card current_card;
    // [Export] public Card player_card;
    [Export] public Health health;

    public int max_health = 20;
   
    public int current_state;

    public override void _Ready()
    {
        current_state = 0;
        health = GetNode<Health>("Health");
    }

    public override void _Process(double delta)
    {
        // //if full health should go in enemy ai node that will make
        // if (health.currentHealth == health.maxHealth)
        // {
        //     current_state = 1; //attack
        //     attack()   
        // }
        // else if (health.currentHealth == (health.maxHealth / 2))
        // {
        //     if (current_card.id == 3) //heal
        //     {
                
        //     }
        // }
    }
    public void attack(Health target, float points)
    {
        target.Damage(points); //placeholder, replace with card types and values
    }
    public void defend(Health target, float points)
    {
        target.Damage(points);
    }
    public void heal(Health target, float points)
    {
        target.Heal(points);
    }

}