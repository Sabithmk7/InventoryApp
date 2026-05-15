using InventoryManagement.API.Data;
using InventoryManagement.API.Interfaces;
using InventoryManagement.Shared.Models;
using InventoryManagement.Shared.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryManagement.API.Services
{
    public class SettingsService : ISettingsService
    {
        private readonly ApplicationDbContext _context;

        public SettingsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<NumberingSetupDto>> GetNumberingSetupsAsync()
        {
            return await _context.DocumentNumberingSetups
                .Select(s => new NumberingSetupDto
                {
                    Id = s.Id,
                    DocumentType = s.DocumentType,
                    Prefix = s.Prefix,
                    Suffix = s.Suffix,
                    Separator = s.Separator,
                    CurrentNumber = s.CurrentNumber,
                    Padding = s.Padding
                })
                .ToListAsync();
        }

        public async Task SaveNumberingSetupAsync(NumberingSetupDto dto)
        {
            var setup = await _context.DocumentNumberingSetups.FindAsync(dto.Id);
            if (setup == null)
            {
                setup = new DocumentNumberingSetup { Id = dto.Id };
                _context.DocumentNumberingSetups.Add(setup);
            }

            setup.DocumentType = dto.DocumentType;
            setup.Prefix = dto.Prefix;
            setup.Suffix = dto.Suffix;
            setup.Separator = dto.Separator;
            setup.CurrentNumber = dto.CurrentNumber;
            setup.Padding = dto.Padding;

            await _context.SaveChangesAsync();
        }
    }
}
