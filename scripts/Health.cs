using Godot;
using System;

public partial class Health : Node
{
	// Called when the node enters the scene tree for the first time.
	[Export] public int maxHealth = 5;
	public int currentHealth{get;private set;}
	[Signal]
	public delegate void HealthEventHandler(int current, int max);
	public override void _Ready()
	{
		currentHealth = maxHealth;
	}
	public void Damage(int damagePoints)
    {
        if (currentHealth > 0)
        {
            currentHealth -= damagePoints;
        }
        EmitSignal(SignalName.Health, currentHealth, maxHealth);
    }
    public void Heal(int healingPoints)
    {
        if (currentHealth < maxHealth)
        {
            currentHealth += healingPoints;
        }
        EmitSignal(SignalName.Health, currentHealth, maxHealth);

    }

}
