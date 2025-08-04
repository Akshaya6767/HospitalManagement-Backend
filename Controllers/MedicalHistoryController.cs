using System.Collections.Generic;
using System.Threading.Tasks;
using HospitalManagement.DTOs;
using HospitalManagement.Models;
using HospitalManagement.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalHistoryController : ControllerBase
    {
        private readonly IMedicalHistoryService _medicalHistoryService;

        public MedicalHistoryController(IMedicalHistoryService medicalHistoryService)
        {
            _medicalHistoryService = medicalHistoryService;
        }

        [HttpPost]
        public async Task<ActionResult<MedicalHistoryDTO>> PostMedicalHistory([FromBody] MedicalHistoryDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _medicalHistoryService.AddMedicalHistoryAsync(dto);

            var result = new MedicalHistoryDTO
            {
                HistoryID = created.HistoryID,
                Diagnosis = created.Diagnosis,
                Treatment = created.Treatment,
                DateOfVisit = created.DateOfVisit,
                PatientID = created.PatientID
            };

            return CreatedAtAction(nameof(GetMedicalHistoryById), new { historyID = result.HistoryID }, result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicalHistory>>> GetAllMedicalHistories()
        {
            var medicalHistories = await _medicalHistoryService.GetAllMedicalHistoriesAsync();
            return Ok(medicalHistories);
        }

        [HttpGet("{historyID}")]
        public async Task<ActionResult<MedicalHistory>> GetMedicalHistoryById(int historyID)
        {
            var medicalHistory = await _medicalHistoryService.GetMedicalHistoryByIdAsync(historyID);
            if (medicalHistory == null)
            {
                return NotFound();
            }
            return Ok(medicalHistory);
        }

        
        [HttpPut("{historyID}")]
public async Task<IActionResult> UpdateMedicalHistory([FromRoute] int historyID, [FromBody] MedicalHistoryDTO medicalHistorydto)
{
    try
    {
        await _medicalHistoryService.UpdateMedicalHistoryAsync(historyID, medicalHistorydto);
        return NoContent();
    }
    catch (KeyNotFoundException)
    {
        return NotFound();
    }
    catch (Exception ex)
    {
        return StatusCode(500, $"Internal server error: {ex.Message}");
    }
}

    }
}
