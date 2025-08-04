using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.DTOs;
using HospitalManagement.Models;
using HospitalManagement.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Repositories.Repository
{
    public class MedicalHistoryRepository : IMedicalHistoryRepository
    {
        private readonly HospitalManagementDbContext _context;

        public MedicalHistoryRepository(HospitalManagementDbContext context)
        {
            _context = context;
        }

        public async Task<MedicalHistory> AddMedicalHistoryAsync(MedicalHistory medicalHistory)
        {
            await _context.MedicalHistories.AddAsync(medicalHistory);
            await _context.SaveChangesAsync();
            return medicalHistory;
        }

        public Task<MedicalHistory> AddMedicalHistoryAsync(MedicalHistoryDTO medicalHistorydto)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<MedicalHistory>> GetAllMedicalHistoriesAsync()
        {
            return await _context.MedicalHistories.ToListAsync();
        }

        public async Task<MedicalHistory> GetMedicalHistoryByIdAsync(int historyID)
        {
            return await _context.MedicalHistories.FindAsync(historyID);
        }

        public async Task UpdateMedicalHistoryAsync(MedicalHistory medicalHistory)
        {
            var existing = await _context.MedicalHistories.FindAsync(medicalHistory.HistoryID);
            if (existing == null)
                throw new KeyNotFoundException($"Medical history with ID {medicalHistory.HistoryID} not found.");

            existing.Diagnosis = medicalHistory.Diagnosis;
            existing.Treatment = medicalHistory.Treatment;
            existing.DateOfVisit = medicalHistory.DateOfVisit;
            existing.PatientID = medicalHistory.PatientID;
            await _context.SaveChangesAsync();
        }
    }
}
