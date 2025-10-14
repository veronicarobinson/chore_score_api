namespace chore_score_api.Models;

public class Chore
{
    // NOTE make sure your property names match your column names, this still works (is_single => IsSingle)
    public int Id { get; set; }
    public string Name { get; set; }

    public string Description { get; set; }

    public bool? IsComplete { get; set; }

    public string Type { get; set; } // ' 'none','bedroom', 'bathroom','kitchen','garage','living room','outside'

    public DateTime? AssignedDate { get; set; }
}

// NOTE we don't need a constructor for out 'backing models