using UnityEngine;

public class Gloob : EchoBase
{
    protected override string attackDesc => "Gloob is the opposite of Bloog and instead of shooting a projectile it rapidly bites its enemies";
    public override string echoName => "Gloob"; 
    protected override int echoId => 4; 
    protected override void FireAt(RobotBase target)
    {
        HandleImpact(target);
    }
}
