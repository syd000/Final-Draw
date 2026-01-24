using Godot;
using System;

public partial class HealthUI : Control
{
    [Export] public TextureRect[] segments;

    public void updateHealth(int current)
    {
        for (int i = 0; i < segments.Length; i++)
        {
            segments[i].Visible = i <current;
        }
    }

}