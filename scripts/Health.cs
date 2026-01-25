using Godot;
using System;

public partial class Health : Node
{
	// Called when the node enters the scene tree for the first time.
	[Export] public float maxHealth = 10.0f;
	public float currentHealth{get;private set;}
	[Signal] public delegate void HealthChangedEventHandler(float current, float maxHealth);
	public override void _Ready()
	{
		currentHealth = maxHealth;
	}
	public void Damage(float damagePoints)
    {
        if (currentHealth > 0)
        {
            currentHealth -= damagePoints;
        }
        EmitSignal(SignalName.HealthChanged, currentHealth, maxHealth);
    }
    public void Heal(float healingPoints)
    {
        if (currentHealth < maxHealth)
        {
            currentHealth += healingPoints;
        }
        EmitSignal(SignalName.HealthChanged, currentHealth, maxHealth);

    }

}
