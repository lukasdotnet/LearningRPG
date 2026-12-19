using Microsoft.Xna.Framework.Graphics;

using LearningRPG.Entities.Items;
using LearningRPG.Components;

namespace LearningRPG.Entities.Inventory;

public class Inventory(Entity parent, int rows = 5, int columns = 8) : Entity(parent)
{
    private readonly Grid<Item> _itemSlots = new(rows, columns);
    private readonly Grid<Item> _trashSlots = new(1, columns);

    private bool TryGetItem(Grid<Item> grid, int row, int column, out Item item)
    {
        item = null;

        if (grid.IsInBounds(row, column)) 
        {
            item = grid.GetTile(row, column);

            return true; 
        }

        return false;
    }

    private bool TryGetNextAvailableSlotIndex(Grid<Item> grid, out int row, out int column)
    {
        grid.GetNextAvailableTileIndex(out int? nextRow, out int? nextColumn);

        if (nextRow == null || nextColumn == null)
        {
            row = -1;
            column = -1;

            return false;
        }

        row = nextRow.Value;
        column = nextColumn.Value;

        return true;
    }

    public bool TryGetItemFromSlots(int row, int column, out Item item)
    {
        return TryGetItem(_itemSlots, row, column, out item);
    }

    public bool TryGetItemFromTrash(int row, int column, out Item item)
    {
        return TryGetItem(_trashSlots, row, column, out item);
    }

    public bool TryGetNextAvailableSlotIndexFromSlots(out int row, out int column)
    {
        return TryGetNextAvailableSlotIndex(_itemSlots, out row, out column);
    }

    public bool TryGetNextAvailableSlotIndexFromTrash(out int row, out int column)
    {
        return TryGetNextAvailableSlotIndex(_trashSlots, out row, out column);
    }
}