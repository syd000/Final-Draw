using Godot;
using System.Reflection.Metadata;
using System.Text;

public partial class ImuUdpReceiver : Node
{
    [Export] public int Port = 9000; 

    private PacketPeerUdp _udp = new PacketPeerUdp();

    public bool AttackMotion;
    public bool DefenseMotion;
    public bool HealMotion;
    public bool NormalMotion;

    public override void _Ready()
    {
        // bind the ports and do the stuff and things
        var err = _udp.Bind(Port, "127.0.0.1");
        if (err != Error.Ok)
            GD.PrintErr($"UDP bind failed: {err}");
        else
            GD.Print($"Listening UDP on 127.0.0.1");
    }

    public override void _Process(double delta)
    {
        while(_udp.GetAvailablePacketCount() > 0)
        {
            var pkt = _udp.GetPacket();
            var msg = Encoding.UTF8.GetString(pkt).Trim();
            Handle(msg);
        }
    }  

    private void Handle(string msg)
    {
        var parts = msg.Split('=', 2);

        //parts[0] should be "Key"
        if (parts[0].Trim() != "Key")
        {
            return;
        }

        //parts[1] is everything after the =
        var motion = parts[1].Trim();

        AttackMotion = motion == "Attack_Motion";
        DefenseMotion = motion == "Defense_Motion";
        HealMotion = motion == "Heal_Motion";
        NormalMotion = motion == "Normal_Motion";
    }
}