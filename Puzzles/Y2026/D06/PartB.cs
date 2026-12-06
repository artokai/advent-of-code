using Artokai.AOC.Core;
using Artokai.AOC.Core.Geometry;

namespace Artokai.AOC.Puzzles.Y2026.D06;

[PuzzleInfo(year: 2026, day: 6, part: 2, title: "Obscured Airfield")]
public class PartB : SolverBase
{
    public override string Solve()
    {
        var worldPos1 = new Vector2DInt(47, 30);
        var worldPos2 = new Vector2DInt(29, 59);
        var worldPos3 = new Vector2DInt(56, 35);

        // Solve the grid in some rotation
        var nodes = InputParser.Parse(Input);
        var grid = new GridSolver().Solve(nodes);
        if (grid is null)
            return "Solution not found!";
        var size = Convert.ToInt32(Math.Sqrt(grid.Length));


        var gridCoord1 = GetCoord(Array.IndexOf(grid, 1), size);
        var gridCoord2 = GetCoord(Array.IndexOf(grid, 2), size);
        var gridCoord3 = GetCoord(Array.IndexOf(grid, 3), size);


        // Find the correct rotation, offset to real world and mirroring
        var rotationCount = -1;
        var offsetX = -1;
        var offsetY = -1;
        var mirrored = false;
        for (var orientation = 0; orientation < 8; orientation++)
        {
            // Rotate & mirror
            rotationCount = orientation % 4;
            mirrored = orientation >= 4;
            var rotatedGridCoord1 = Rotate(gridCoord1, rotationCount, size);
            var rotatedGridCoord2 = Rotate(gridCoord2, rotationCount, size);
            var rotatedGridCoord3 = Rotate(gridCoord3, rotationCount, size);
            if (mirrored)
            {
                rotatedGridCoord1 = Mirror(rotatedGridCoord1, size);
                rotatedGridCoord2 = Mirror(rotatedGridCoord2, size);
                rotatedGridCoord3 = Mirror(rotatedGridCoord3, size);
            }

            // Find translation offset
            offsetX = worldPos1.X - rotatedGridCoord1.X;
            offsetY = worldPos1.Y - rotatedGridCoord1.Y;

            // Check if all given coordinates match
            var allMatch = (
                rotatedGridCoord1.X + offsetX == worldPos1.X && rotatedGridCoord1.Y + offsetY == worldPos1.Y &&
                rotatedGridCoord2.X + offsetX == worldPos2.X && rotatedGridCoord2.Y + offsetY == worldPos2.Y &&
                rotatedGridCoord3.X + offsetX == worldPos3.X && rotatedGridCoord3.Y + offsetY == worldPos3.Y
            );
            if (allMatch)
            {
                break;
            }
        }

        if (rotationCount < 0)
        {
            return "No matching rotation found!";
        }

        // Find the cell 2026 and translate it to the real world
        var gridCoord2026 = GetCoord(Array.IndexOf(grid, 2026), size);
        var rotatedGridCoord2026 = Rotate(gridCoord2026, rotationCount, size);
        if (mirrored)
        {
            rotatedGridCoord2026 = Mirror(rotatedGridCoord2026, size);
        }

        var worldCoord2026 = new Vector2DInt(rotatedGridCoord2026.X + offsetX, rotatedGridCoord2026.Y + offsetY);
        return $"{worldCoord2026.X},{worldCoord2026.Y}";
    }

    private Vector2DInt GetCoord(int index, int size)
    {
        return new Vector2DInt(index % size, index / size);
    }

    private Vector2DInt Rotate(Vector2DInt coord, int rotations, int size)
    {
        // We want to rotate around grid center, so translate the origin to there first
        var centre = new Vector2DInt(size / 2, size / 2);
        coord -= centre;

        for (var n = 0; n < rotations; n++)
            coord = coord.TurnRight();

        // Move back away from center
        return coord + centre;
    }

    private Vector2DInt Mirror(Vector2DInt coord, int size)
    {
        return new Vector2DInt(size - 1 - coord.X, coord.Y);
    }
}
