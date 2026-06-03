namespace Game.Attack
{
    public sealed class PunchAttackComponentView : BaseAttackComponentView<PunchAttackRequestComponent>
    {
        protected override string AnimationName() => "BlowForward";
    }
}