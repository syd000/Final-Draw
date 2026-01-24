using Godot;
using System;

public partial class Health : Control
{
    public TextureRect[] segments;
    public int health, maxHealth;

    public override void _Ready()
    {
        maxHealth = 5;
        segments = new TextureRect[5];
        for (int i = 0; i < 5; i++)
        {
            segments[i] = GetNode<TextureRect>($"HBoxContainer/TextureRect{i+1}");
        }

        health = maxHealth;
    }
    public void healthBarFill()
    {
        for (int i = 0; i < segments.Length; i++)
        {
            segments[i].Visible = !DisplayHealthPoints(health, i);
        }
    }
    public void Damage(int damagePoints)
    {
        if (health > 0)
        {
            health -= damagePoints;
        }
        healthBarFill();
    }
    public void Heal(int healingPoints)
    {
        if (health < maxHealth)
        {
            health += healingPoints;
        }
        healthBarFill();
    }
    public bool DisplayHealthPoints(float _health, int pointNum)
    {
        return (pointNum >= _health);
    }

}