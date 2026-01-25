using Godot;
using System; 
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

public partial class Player : Node2D
{
	[Export] public Cards current_card;
	[Export] public Cards next_card;
	public int current_state; 
	public bool defending = false;
	public float debuff;
	

	// player technically constructor 
	public override void _Ready()
	{
		debuff = 1.0f;
		current_state = 0; 
	}

	public void attack(Health target, float points)
	{
		target.Damage(points*debuff); //placeholder, replace with card types and values
	}
	public void heal(Health target, float points)
	{
		target.Heal(points);
	}
}
