using Godot;
using System;

public partial class HealthUI : Control
{
    private TextureRect[] segments;
    private Texture2D full, half, empty;
    //full 0, half 1, empty 2
    

    public override void _Ready()
    {
        segments = new TextureRect[5]; // number of segments
        full = GD.Load<Texture2D>($"res://UI/Heart{0}.png");
        half = GD.Load<Texture2D>($"res://UI/Heart{1}.png");
        empty = GD.Load<Texture2D>($"res://UI/Heart{2}.png");
        for (int i = 0; i < 5; i++)
        {
            segments[i] = GetNode<TextureRect>($"HBoxContainer/TextureRect{i+1}");
            segments[i].Texture = full;
        }

    }
    public void UpdateHealth(float current, float maxHealth) //need to change to handle halfs
    {

        for (int i = 0; i < segments.Length; i++)
        {
            float heartHealth = current - (i*2);
            if (heartHealth >= 2)
            {
                segments[i].Texture = full;
            } else if(heartHealth == 1)
            {
                segments[i].Texture = half;
            }
            else
            {
                segments[i].Texture = empty;
            }
        }
    }

}