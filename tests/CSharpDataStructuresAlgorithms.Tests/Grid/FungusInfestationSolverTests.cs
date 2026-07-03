using CSharpDataStructuresAlgorithms.Grid;

namespace CSharpDataStructuresAlgorithms.Tests;

internal static class FungusInfestationSolverTests
{
    public static void Register(TestRunner runner)
    {
        runner.Run("Fungus solver handles representative finite maze", RepresentativeFiniteMaze);
        runner.Run("Fungus solver returns indefinite survival for unreachable infection", UnreachableInfectionReturnsIndefinite);
        runner.Run("Fungus solver handles no fungus source as indefinite survival", NoFungusReturnsIndefinite);
        runner.Run("Fungus solver blocks steps into infected cells", BlocksUnsafeRoutes);
        runner.Run("Fungus solver validates malformed grids", RejectsMalformedGrids);
    }

    private static void RepresentativeFiniteMaze()
    {
        string[] grid =
        {
            "F..",
            ".$.",
            "..."
        };

        Check.Equal(4, FungusInfestationSolver.MaxSurvivalHours(grid));
    }

    private static void UnreachableInfectionReturnsIndefinite()
    {
        string[] grid =
        {
            "$..",
            "###",
            "F.."
        };

        Check.Equal(-1, FungusInfestationSolver.MaxSurvivalHours(grid));
    }

    private static void NoFungusReturnsIndefinite()
    {
        Check.Equal(-1, FungusInfestationSolver.MaxSurvivalHours(new[] { "$.." }));
    }

    private static void BlocksUnsafeRoutes()
    {
        string[] grid = { "F..$" };
        Check.Equal(3, FungusInfestationSolver.MaxSurvivalHours(grid));
    }

    private static void RejectsMalformedGrids()
    {
        Check.Throws<ArgumentNullException>(() => FungusInfestationSolver.MaxSurvivalHours(null!));
        Check.Throws<ArgumentException>(() => FungusInfestationSolver.MaxSurvivalHours(Array.Empty<string>()));
        Check.Throws<ArgumentException>(() => FungusInfestationSolver.MaxSurvivalHours(new string[] { null! }));
        Check.Throws<ArgumentException>(() => FungusInfestationSolver.MaxSurvivalHours(new[] { "$", ".." }));
        Check.Throws<ArgumentException>(() => FungusInfestationSolver.MaxSurvivalHours(new[] { "..." }));
        Check.Throws<ArgumentException>(() => FungusInfestationSolver.MaxSurvivalHours(new[] { "$$" }));
        Check.Throws<ArgumentException>(() => FungusInfestationSolver.MaxSurvivalHours(new[] { "$x" }));
    }
}
