using Godot;
using System;

public partial class HealthUI : Control
{
    [Export] public TextureRect[] segments;
    public int magic = 5;
    public override void _Ready()
    {
        segments = new TextureRect[magic]; // number of segments
        for (int i = 0; i < 5; i++)
        {
            segments[i] = GetNode<TextureRect>($"HBoxContainer/TextureRect{i+1}");
        }

    }
    public void UpdateHealth(float current, float maxHealth) //need to change to handle halfs
    {
        for (int i = 0; i < segments.Length; i++)
        {
            segments[i].Visible = i<current ? true: false;
        }
    }

}