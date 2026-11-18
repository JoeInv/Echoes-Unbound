using UnityEngine;

public class Nomed : EchoBase
{
    protected override string attackDesc => "Shoots a projectile that can hit enemies from any distance";
    public override string echoName => "Nomed"; 
    protected override int echoId => 3; 

    //Nomed doesn't have any specific attack animations 
    protected override void PlayAttackAnimation(RobotBase target)
    {
        
    }
}
