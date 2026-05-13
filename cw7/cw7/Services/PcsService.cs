using Microsoft.EntityFrameworkCore;
using cw7.Contexts;
using cw7.DTOs;
using cw7.Models;

namespace cw7.Services;

public class PcsService : IPcsService
{
    private readonly AppDbContext _context;

    public PcsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PCGetDto>> GetPcsAsync()
    {
        return await _context.PCs
            .Select(p => new PCGetDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock
            })
            .ToListAsync();
    }

    public async Task<PCDetailsDto?> GetPcWithComponentsAsync(int id)
    {
        var pc = await _context.PCs
            .Include(p => p.PCComponents)
                .ThenInclude(pcc => pcc.Component)
                    .ThenInclude(c => c.ComponentType)
            .Include(p => p.PCComponents)
                .ThenInclude(pcc => pcc.Component)
                    .ThenInclude(c => c.ComponentManufacturer)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pc == null)
        {
            return null;
        }

        return new PCDetailsDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PCComponents.Select(pcc => new PCComponentDto
            {
                Amount = pcc.Amount,
                Component = new ComponentDto
                {
                    Code = pcc.Component.Code,
                    Name = pcc.Component.Name,
                    Description = pcc.Component.Description,
                    Manufacturer = new ManufacturerDto
                    {
                        Id = pcc.Component.ComponentManufacturer.Id,
                        Abbreviation = pcc.Component.ComponentManufacturer.Abbreviation,
                        FullName = pcc.Component.ComponentManufacturer.FullName,
                        FoundationDate = pcc.Component.ComponentManufacturer.FoundationDate
                    },
                    Type = new TypeDto
                    {
                        Id = pcc.Component.ComponentType.Id,
                        Abbreviation = pcc.Component.ComponentType.Abbreviation,
                        Name = pcc.Component.ComponentType.Name
                    }
                }
            }).ToList()
        };
    }

    public async Task<PCGetDto> AddPcAsync(PCCreateDto dto)
    {
        var pc = new PC
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        await _context.PCs.AddAsync(pc);
        await _context.SaveChangesAsync();

        return new PCGetDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<bool> UpdatePcAsync(int id, PCCreateDto dto)
    {
        var pc = await _context.PCs.FindAsync(id);

        if (pc == null)
        {
            return false;
        }

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeletePcAsync(int id)
    {
        var pc = await _context.PCs.FindAsync(id);

        if (pc == null)
        {
            return false;
        }

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }
}