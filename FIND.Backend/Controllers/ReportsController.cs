using FIND.Backend.Data;
using FIND.Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace FIND.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly FindDbContext _context;

    public ReportsController(FindDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetReports()
    {
        return Ok(_context.LostFoundReports.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetReport(int id)
    {
        var report = _context.LostFoundReports.Find(id);

        if (report == null)
            return NotFound();

        return Ok(report);
    }

    [HttpPost]
    public IActionResult CreateReport(LostFoundReport report)
    {
        _context.LostFoundReports.Add(report);

        _context.SaveChanges();

        return CreatedAtAction(
            nameof(GetReport),
            new { id = report.ReportId },
            report);
    }
}