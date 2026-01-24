using Godot;
using System;

public partial class HealthUI : Control
{
    [Export] public TextureRect[] segments;
    public int magic = 5;

    public void UpdateHealth(float current) //need to change to handle halfs
    {
        for (int i = 0; i < segments.Length; i++)
        {
            segments[i].Visible = i <current;
        }
    }

}