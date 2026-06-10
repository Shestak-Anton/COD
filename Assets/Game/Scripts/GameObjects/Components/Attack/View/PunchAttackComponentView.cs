namespace Game.Scripts.GameObjects.Components.Attack.View
{
    public sealed class PunchAttackComponentView : BaseAttackComponentView<PunchAttackRequestComponent>
    {
        protected override string AnimationName() => "BlowForward";
    }
}