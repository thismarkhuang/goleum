using Verse;

namespace Goleum;

public sealed class BoundStonecaster : ThingWithComps
{
    public override void Notify_Equipped(Pawn pawn)
    {
        if (pawn.def.defName != "Goleum_Soldier")
        {
            Destroy();
            return;
        }

        base.Notify_Equipped(pawn);
    }
}
