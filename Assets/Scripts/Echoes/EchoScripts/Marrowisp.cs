using UnityEngine;

public class Marrowisp : EchoBase
{
    protected override string attackDesc => "Shoots a basic projectile at its enemies";
    public override string echoName => "Marrowisp"; 
    protected override int echoId => 5; 

    //Marrowisp doesn't have any animations so this needs to be overridden
    protected override void PlayAttackAnimation(RobotBase target)
    {
        
    }
}
