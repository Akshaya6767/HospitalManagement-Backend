using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HospitalManagement.DTOs;
using HospitalManagement.Services.Interface;
using HospitalManagement.Services.Service;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppoinmentService _service;

        public AppointmentController(AppointmentService service)
        {
            _service = service;
        }

        [HttpPost]
public async Task<IActionResult> Create([FromBody] AppointmentDTO dto)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);
    try
    {
        var created = await _service.CreateAsync(dto);
        if (created == null)
            return BadRequest("Appointment could not be created.");
        return CreatedAtAction(nameof(GetAll), new { id = created.AppointmentID }, created);
    }
    catch (Exception ex)
    {
        return StatusCode(500, $"Internal server error: {ex.Message}");
    }
}

        [HttpPut("{id}")]
public async Task<IActionResult> Update(int id, [FromBody] AppointmentDTO dto)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);
    try
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (updated == null)
            return NotFound();
        return Ok(updated);
    }
    catch (Exception ex)
    {
        return StatusCode(500, $"Internal server error: {ex.Message}");
    }
}

        [HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id)
{
    try
    {
        var deleted = await _service.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
    catch (Exception ex)
    {
        return StatusCode(500, $"Internal server error: {ex.Message}");
    }
}

        [HttpGet("doctor/{doctorId}")]
public async Task<IActionResult> GetByDoctor(int doctorId)
{
    try
    {
        var result = await _service.GetByDoctorIdAsync(doctorId);
        if (result == null)
            return NotFound();
        return Ok(result);
    }
    catch (Exception ex)
    {
        return StatusCode(500, $"Internal server error: {ex.Message}");
    }
}

        [HttpGet("upcoming/{phoneNumber}")]
public async Task<IActionResult> GetUpcoming(int phoneNumber)
{
    try
    {
        var result = await _service.GetUpcomingByPatientAsync(phoneNumber);
        if (result == null)
            return NotFound();
        return Ok(result);
    }
    catch (Exception ex)
    {
        return StatusCode(500, $"Internal server error: {ex.Message}");
    }
}

        [HttpGet]
public async Task<IActionResult> GetAll()
{
    try
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }
    catch (Exception ex)
    {
        return StatusCode(500, $"Internal server error: {ex.Message}");
    }
}
    }
}

