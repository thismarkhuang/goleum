using RimWorld;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace Goleum;

internal static class WorkingGolem
{
    internal static readonly ThingDef Race = DefDatabase<ThingDef>.GetNamed("Goleum_Working");
    internal static readonly PawnKindDef Kind = DefDatabase<PawnKindDef>.GetNamed("Goleum_WorkingKind");
    internal static readonly HediffDef InertMind = DefDatabase<HediffDef>.GetNamed("Goleum_InertMind");
    internal static readonly BackstoryDef Shaped = DefDatabase<BackstoryDef>.GetNamed("Goleum_Shaped");
    internal static readonly BackstoryDef Awakened = DefDatabase<BackstoryDef>.GetNamed("Goleum_Awakened");

    internal static bool IsWorkingGolem(Pawn pawn) => pawn.def == Race;

    internal static void Awaken(Pawn pawn)
    {
        pawn.story.Childhood = Shaped;
        pawn.story.Adulthood = Awakened;
        foreach (var trait in pawn.story.traits.allTraits.ToList())
            pawn.story.traits.RemoveTrait(trait, true);

        if (pawn.health.hediffSet.GetFirstHediffOfDef(InertMind) == null)
            pawn.health.AddHediff(InertMind);
        pawn.needs.AddOrRemoveNeedsAsAppropriate();

        foreach (var skill in DefDatabase<SkillDef>.AllDefsListForReading)
            pawn.skills.GetSkill(skill).Level = skill.defName is "Shooting" or "Melee" ? 5 : 10;

        pawn.workSettings.EnableAndInitializeIfNotAlreadyInitialized();
        pawn.workSettings.SetPriority(WorkTypeDefOf.Crafting, 3);
    }

    internal static void Restore(Pawn pawn)
    {
        if (pawn.health.hediffSet.GetFirstHediffOfDef(InertMind) == null)
            pawn.health.AddHediff(InertMind);
        pawn.needs.AddOrRemoveNeedsAsAppropriate();
    }
}

public sealed class CreateWorkingGolem : RecipeWorker
{
    public override void Notify_IterationCompleted(Pawn billDoer, List<Thing> ingredients)
    {
        var pawn = PawnGenerator.GeneratePawn(WorkingGolem.Kind, Faction.OfPlayer);
        WorkingGolem.Awaken(pawn);
        if (!CellFinder.TryFindRandomSpawnCellForPawnNear(billDoer.Position, billDoer.Map, out var cell, 2))
            cell = billDoer.Position;
        GenSpawn.Spawn(pawn, cell, billDoer.Map);
    }
}

public sealed class WorkingCorpseFilter : SpecialThingFilterWorker
{
    public override bool CanEverMatch(ThingDef def) => def.IsCorpse;

    public override bool Matches(Thing thing) => thing is Corpse corpse
        && WorkingGolem.IsWorkingGolem(corpse.InnerPawn)
        && corpse.InnerPawn.Dead;
}

public sealed class ReviveWorkingGolem : RecipeWorker
{
    public override void ConsumeIngredient(Thing ingredient, RecipeDef recipe, Map map)
    {
        if (ingredient is not Corpse)
            base.ConsumeIngredient(ingredient, recipe, map);
    }

    public override void Notify_IterationCompleted(Pawn billDoer, List<Thing> ingredients)
    {
        var corpse = ingredients.OfType<Corpse>().FirstOrDefault(c => WorkingGolem.IsWorkingGolem(c.InnerPawn));
        if (corpse == null)
        {
            Log.Error("Goleum revival bill completed without a working golem body.");
            return;
        }

        var pawn = corpse.InnerPawn;
        var options = new ResurrectionParams { restoreMissingParts = false, gettingScarsChance = 0f };
        if (!ResurrectionUtility.TryResurrect(pawn, options))
        {
            Log.Warning("Goleum could not revive the selected working golem.");
            return;
        }

        pawn.SetFaction(Faction.OfPlayer);
        WorkingGolem.Restore(pawn);
    }
}
