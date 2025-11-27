using APPVVideoclub.DTOs;
using APPVVideoclub.Models;

namespace APPVVideoclub.Services
{
    public interface IPeliculaService
    {
        Task<IEnumerable<GetPeliculaDto>> GetAllAsync();
        Task<GetPeliculaDto?> GetByIdAsync(int id);
        Task<GetPeliculaDto> CreateAsync(CreatePeliculaDto dto);
        Task<GetPeliculaDto?> UpdateAsync(int id, UpdatePeliculaDto pelicula);
        Task<bool> DeleteAsync(int id);
    }
}
