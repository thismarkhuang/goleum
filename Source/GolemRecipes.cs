using RimWorld;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace Goleum;

public abstract class CreateGolem : RecipeWorker
{
    protected abstract string KindName { get; }

    public override void Notify_IterationCompleted(Pawn billDoer, List<Thing> ingredients)
    {
        var kind = DefDatabase<PawnKindDef>.GetNamed(KindName);
        var pawn = PawnGenerator.GeneratePawn(kind, Faction.OfPlayer);
        if (!CellFinder.TryFindRandomSpawnCellForPawnNear(billDoer.Position, billDoer.Map, out var cell, 2))
            cell = billDoer.Position;
        GenSpawn.Spawn(pawn, cell, billDoer.Map);
    }
}

public sealed class CreateWorkingGolem : CreateGolem
{
    protected override string KindName => "Goleum_WorkingKind";
}

public sealed class CreateSoldierGolem : CreateGolem
{
    protected override string KindName => "Goleum_SoldierKind";
}

public abstract class GolemCounter : RecipeWorkerCounter
{
    protected abstract string RaceName { get; }

    public override bool CanCountProducts(Bill_Production bill) => true;

    public override int CountProducts(Bill_Production bill)
    {
        var pawns = bill.Map?.mapPawns?.AllPawnsSpawned;
        return pawns?.Count(p => p.def.defName == RaceName && p.Faction == Faction.OfPlayer && !p.Dead) ?? 0;
    }

    public override string ProductsDescription(Bill_Production bill) => "living golems on this map";
}

public sealed class WorkingGolemCounter : GolemCounter
{
    protected override string RaceName => "Goleum_Working";
}

public sealed class SoldierGolemCounter : GolemCounter
{
    protected override string RaceName => "Goleum_Soldier";
}

public abstract class GolemCorpseFilter : SpecialThingFilterWorker
{
    protected abstract string RaceName { get; }
    public override bool CanEverMatch(ThingDef def) => def.IsCorpse;
    public override bool Matches(Thing thing) => thing is Corpse corpse
        && corpse.InnerPawn.def.defName == RaceName && corpse.InnerPawn.Dead;
}

public sealed class WorkingCorpseFilter : GolemCorpseFilter
{
    protected override string RaceName => "Goleum_Working";
}

public sealed class SoldierCorpseFilter : GolemCorpseFilter
{
    protected override string RaceName => "Goleum_Soldier";
}

public abstract class ReviveGolem : RecipeWorker
{
    protected abstract string RaceName { get; }

    public override void ConsumeIngredient(Thing ingredient, RecipeDef recipe, Map map)
    {
        if (ingredient is not Corpse) base.ConsumeIngredient(ingredient, recipe, map);
    }

    public override void Notify_IterationCompleted(Pawn billDoer, List<Thing> ingredients)
    {
        var corpse = ingredients.OfType<Corpse>().FirstOrDefault(c => c.InnerPawn.def.defName == RaceName);
        if (corpse == null)
        {
            Log.Error($"Goleum revival bill completed without a {RaceName} body.");
            return;
        }

        var pawn = corpse.InnerPawn;
        var options = new ResurrectionParams { restoreMissingParts = false, gettingScarsChance = 0f };
        if (!ResurrectionUtility.TryResurrect(pawn, options))
        {
            Log.Warning($"Goleum could not revive the selected {RaceName}.");
            return;
        }

        pawn.SetFaction(Faction.OfPlayer);
        if (pawn is GolemPawn golem)
        {
            golem.ConfigureIfNeeded();
            golem.RestoreMind();
        }
    }
}

public sealed class ReviveWorkingGolem : ReviveGolem
{
    protected override string RaceName => "Goleum_Working";
}

public sealed class ReviveSoldierGolem : ReviveGolem
{
    protected override string RaceName => "Goleum_Soldier";
}
