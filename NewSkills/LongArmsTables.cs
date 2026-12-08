using System.Collections.Generic;

namespace NewSkills
{
    public static class LongArmsTables
    {
        public static void Build()
        {
        
                OffsetGroups.InvertedStandardTableWithCorners =
        ExtendHorizontal(Extend(OffsetGroups.InvertedStandardTableWithCorners));
    OffsetGroups.InvertedStandardTable =
        ExtendHorizontal(Extend(OffsetGroups.InvertedStandardTable));
        }

        private static CellOffset[][] Extend(CellOffset[][] vanilla)
        {
            var extras = new List<CellOffset[]>(vanilla.Length / 4);
            foreach (var row in vanilla)
            {
                // Só linhas "canônicas" (x >= 0); o Mirror gera as espelhadas.
                if (row[0].y == 3 && row[0].x >= 0)
                    extras.Add(ShiftRow(row, +1));
                else if (row[0].y == -3 && row[0].x >= 0)
                    extras.Add(ShiftRow(row, -1));
            }
            var mirrored = OffsetTable.Mirror(extras.ToArray());
            var combined = new List<CellOffset[]>(vanilla.Length + mirrored.Length);
            combined.AddRange(vanilla);
            combined.AddRange(mirrored);
            return combined.ToArray();
        }

        private static CellOffset[][] ExtendHorizontal(CellOffset[][] vanilla)
{
    // Padrão emprestado do InvertedWideTable vanilla:
    // x=3 apenas em y ∈ {-1, 0, 1} — mesma contenção do design original.
    var extras = new List<CellOffset[]>
    {
        new[] { new CellOffset(3, 0), new CellOffset(2, 0), new CellOffset(1, 0) },
        new[] { new CellOffset(3, 1), new CellOffset(2, 1), new CellOffset(1, 1) },
        new[] { new CellOffset(3, -1), new CellOffset(2, -1), new CellOffset(1, -1) }
    };
    var mirrored = OffsetTable.Mirror(extras.ToArray()); // gera as x=-3
    var combined = new List<CellOffset[]>(vanilla.Length + mirrored.Length);
    combined.AddRange(vanilla);
    combined.AddRange(mirrored);
    return combined.ToArray();
}

        // Padrão vanilla: a rota da altura N repete a rota da altura N-1
        // com a célula-alvo anterior como primeiro degrau.
        // Ex.: (0,3)->(0,2),(0,1)  vira  (0,4)->(0,3),(0,2),(0,1)
        private static CellOffset[] ShiftRow(CellOffset[] row, int dy)
        {
            var newRow = new CellOffset[row.Length + 1];
            newRow[0] = new CellOffset(row[0].x, row[0].y + dy);
            newRow[1] = row[0];
            for (int i = 1; i < row.Length; i++)
                newRow[i + 1] = row[i];
            return newRow;
        }
    }
}