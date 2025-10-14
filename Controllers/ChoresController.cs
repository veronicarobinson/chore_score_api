namespace chore_score_api.Controllers;

[ApiController] // data annotation, denotes that this class is an ApiController
[Route("api/chores")] // super('api/chores')
public class ChoresController : ControllerBase
{
    // NOTE dependency injection - make sure you register your dependencies in the Startup.cs ConfigureServices method!
    private readonly ChoresService _choresService;
    public ChoresController(ChoresService choresService)
    {
        _choresService = choresService;
    }

    [HttpGet]
    public ActionResult<List<Chore>> GetAllChores()
    {
        try
        {
            List<Chore> chores = _choresService.GetAllChores();
            return Ok(chores); // 200 ok response
        }
        catch (Exception exception)
        {
            return BadRequest(exception.Message); //400 response
        }
    }

    [HttpGet("{choreId}")] //.get('/:choreId', this.getChoreById)
    public ActionResult<Chore> GetChoreById(int choreId)
    {
        try
        {
            Chore chore = _choresService.GetChoreById(choreId);
            return Ok(chore);
        }
        catch (Exception exception)
        {
            return BadRequest(exception.Message); //400 response
        }
    }

    [HttpPost]
    public ActionResult<Chore> CreateChore([FromBody] Chore choreData)
    {
        try
        {
            Chore chore = _choresService.CreateChore(choreData);
            return Ok(chore);
        }
        catch (Exception exception)
        {
            return BadRequest(exception.Message); //400 response
        }
    }


    [HttpDelete("{choreId}")]
    public ActionResult<string> DeleteChore(int choreId)
    {
        try
        {
            _choresService.DeleteChore(choreId);
            return Ok("Chore was deleted!");
        }
        catch (Exception exception)
        {
            return BadRequest(exception.Message); //400 response
        }
    }

    [HttpPost("{choreId}")]
    public ActionResult<Chore> UpdateChore(int choreId, [FromBody] Chore updateData)
    {
        try
        {
            Chore chore = _choresService.UpdateChore(choreId, updateData);
            return Ok(chore);
        }
        catch (Exception exception)
        {
            return BadRequest(exception.Message); //400 response
        }
    }


}