using DefaultNamespace;
using Microsoft.AspNetCore.Mvc;

namespace WaterProject.API.Controllers;

[Route("/[controller]")]
[ApiController]

public class WaterController : ControllerBase
{
    private WaterDbContext _waterContext;

    public WaterController(WaterDbContext temp) => _waterContext = temp;
    
    [HttpGet("AllProjects")]
    public IEnumerable<Project> GetProjects()
    {
        var allProjects = _waterContext.Projects.ToList();
        return allProjects;
    }

    [HttpGet("FunctionalProjects")]
    public IEnumerable<Project> GetFunctionalProjects()
    {
        var functionalProjects =
            _waterContext.Projects.Where(p => p.ProjectFunctionalityStatus == "Functional").ToList();
        return functionalProjects;
    }
}