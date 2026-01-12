using Api.Dto.Response;
using Infrastructure.Persistence.SqlServer.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class MigrationsController : ControllerBase {
    private readonly EntityFrameworkDbContext _context;
    private readonly ILogger<MigrationsController> _logger;

    public MigrationsController(EntityFrameworkDbContext context, ILogger<MigrationsController> logger) {
        _context = context;
        _logger = logger;
    }

    [HttpPut]
    [Route("update")]
    public async Task<IActionResult> UpdateMigrations() {
        ApiResponse response = new();
        try {
            _context.Database.Migrate();
            _logger.LogInformation("Migraciones aplicadas correctamente.");
            response.CreateResponseOk("Migraciones aplicadas correctamente.");
        } catch(Exception ex) {
            _logger.LogError(ex, "Error al aplicar migraciones");
            response.CreateResponseError(ex, "Error al aplicar migraciones.");
        }
        return StatusCode((int)response.StatusCode, response);
    }
}
