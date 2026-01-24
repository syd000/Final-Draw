using Godot;
using System;

public partial class Health : Node
{
	// Called when the node enters the scene tree for the first time.
	[Export] public float maxHealth = 5.0f;
	public float currentHealth{get;private set;}
	[Signal]
	public delegate void HealthChangedEventHandler(float current);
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
        EmitSignal(SignalName.HealthChanged, currentHealth);
		GD.Print("Health signal emitted: ", currentHealth);
    }
    public void Heal(float healingPoints)
    {
        if (currentHealth < maxHealth)
        {
            currentHealth += healingPoints;
        }
        EmitSignal(SignalName.HealthChanged, currentHealth);
		GD.Print("Health signal emitted: ", currentHealth);

    }

}
