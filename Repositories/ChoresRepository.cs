

namespace chore_score_api.Repositories;

public class ChoresRepository
{
    private readonly IDbConnection _db;

    // REVIEW IDbConnection dependecy is already regiestered in Startup.cs
    public ChoresRepository(IDbConnection db)
    {
        _db = db; // dbContext
    }

    public List<Chore> GetAllChores()
    {
        string sql = "SELECT * FROM chores;";

        List<Chore> chores = _db.Query<Chore>(sql).ToList();
        return chores;
    }

    public Chore GetChoreById(int choreId)
    {
        string sql = "SELECT * FROM chores WHERE id = @ChoreId";
        object paramObject = new { ChoreId = choreId };
        Chore chore = _db.Query<Chore>(sql, paramObject).SingleOrDefault();
        return chore;
    }

    public Chore CreateChore(Chore choreData)
    {
        // NOTE it's possible to run two sql statements, make sure your separate them with semi-colons
        string sql = @"
        INSERT INTO 
        chores
        (@Name, @Description, @IsComplete, @Type, @AssignedDate);

        SELECT * FROM chores WHERE id = LAST_INSERT_ID();
        ";

        Chore chore = _db.Query<Chore>(sql, choreData).SingleOrDefault();
        return chore;
    }


    public void DeleteChore(int choreId)
    {
        string sql = "DELETE FROM chores WHERE id = @ChoreId";
        object paramObject = new { ChoreId = choreId };

        // NOTE execute just runs our sql against our database, and returns how many rows were affected by that statement.
        int rowsAffected = _db.Execute(sql, paramObject);

        if (rowsAffected != 1)
        {
            throw new Exception(rowsAffected + " rows were deleted. Was expecting 1 row.");
        }
    }

    public void UpdateChore(Chore chore)

    { //values must match Database defined value = @MySql Model defined value
        string sql = @"
        UPDATE chores
        SET
        name = @Name,
        description = @Description, 
        is_complete = @IsComplete, 
        type = @Type,
        assignedDate = @AssignedDate
        WHERE 
        id = @Id LIMIT 1;
        "; // any ; inside of "" denotes the end of the function, that way if there is multiple it will run one completely, then the other. LIMIT 1 will only update a single row instead of the entire table.

        int rowsAffected = _db.Execute(sql, chore);
        if (rowsAffected != 1)
        {
            throw new Exception(rowsAffected + " rows were affected. Was expecting 1.");
        }
    }
}