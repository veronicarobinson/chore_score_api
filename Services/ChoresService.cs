
namespace chore_score_api.Services;

public class ChoresService
{

    private readonly ChoresRepository _repository;

    public ChoresService(ChoresRepository repository)
    {
        _repository = repository;
    }


    public List<Chore> GetAllChores()
    {
        List<Chore> chores = _repository.GetAllChores();
        return chores;
    }

    public Chore GetChoreById(int choreId)
    {
        Chore chore = _repository.GetChoreById(choreId);
        if (chore == null)
        {
            throw new Exception("No chore found with the id of " + choreId);
        }
        return chore;
    }

    public Chore CreateChore(Chore choreData)
    {
        Chore chore = _repository.CreateChore(choreData);
        return chore;
    }

    public void DeleteChore(int choreId)
    {
        _repository.DeleteChore(choreId);
    }

    public Chore UpdateChore(int choreId, Chore updateData)
    {
        //NOTE we get original "chore" out of database, change properties, then send to our repository level
        Chore originalChore = GetChoreById(choreId);
        originalChore.Name = updateData.Name ?? originalChore.Name;
        originalChore.Description = updateData.Description ?? originalChore.Description;
        originalChore.IsComplete = updateData.IsComplete ?? originalChore.IsComplete;
        originalChore.Type = updateData.Type ?? originalChore.Type;
        originalChore.AssignedDate = updateData.AssignedDate ?? originalChore.AssignedDate;

        //Only input values that can change, ?? CAN NOT work on Bool and Int, UNTIL ? is added to model.
        _repository.UpdateChore(originalChore);
        return originalChore;

    }
}