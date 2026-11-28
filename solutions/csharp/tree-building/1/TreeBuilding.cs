using System;
using System.Collections.Generic;
using System.Linq;

public class TreeBuildingRecord
{
    public int ParentId { get; set; }
    public int RecordId { get; set; }
}

public class Tree
{
    public int Id { get; set; }
    public int ParentId { get; set; }

    public List<Tree> Children { get; set; }

    public bool IsLeaf => Children.Count == 0;
}

public static class TreeBuilder
{
    public static Tree BuildTree(IEnumerable<TreeBuildingRecord> records)
    {
        var ordered = records.OrderBy(r => r.RecordId).ToList();

        if (ordered.Count == 0)
            throw new ArgumentException("Список записів порожній.");

        var nodes = new Tree[ordered.Count];

        for (int i = 0; i < ordered.Count; i++)
        {
            var record = ordered[i];

            // після сортування ідентифікатори мають бути рівно 0, 1, 2, ...
            if (record.RecordId != i)
                throw new ArgumentException("Ідентифікатори мають бути послідовними.");

            bool isRoot = i == 0;

            if (isRoot && record.ParentId != 0)
                throw new ArgumentException("Батьківський ідентифікатор кореня має дорівнювати 0.");

            if (!isRoot && record.ParentId >= record.RecordId)
                throw new ArgumentException("Батьківський ідентифікатор має бути меншим за власний.");

            nodes[i] = new Tree
            {
                Id = record.RecordId,
                ParentId = record.ParentId,
                Children = new List<Tree>()
            };
        }

        // індекс у масиві збігається з Id, тому батька знаходимо за O(1)
        for (int i = 1; i < nodes.Length; i++)
            nodes[nodes[i].ParentId].Children.Add(nodes[i]);

        return nodes[0];
    }
}