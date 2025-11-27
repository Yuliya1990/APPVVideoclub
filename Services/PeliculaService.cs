using APPVVideoclub.DTOs;
using APPVVideoclub.Models;
using APPVVideoclub.Repositories;
using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace APPVVideoclub.Services
{
    public class PeliculaService : IPeliculaService
    {
        private readonly IGenericRepository<Pelicula> _repository;

        public PeliculaService(IGenericRepository<Pelicula> repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<GetPeliculaDto>> GetAllAsync()
        {
            var peliculas = await _repository.GetAllAsync();
            var dtos = peliculas.Select(x => new GetPeliculaDto
            {
                PeliculaId = x.PeliculaId,
                Nombre = x.Nombre,
                Director = x.Director,
                FechaEstreno = x.FechaEstreno,
                PrecioAlquiler = x.PrecioAlquiler,
                VideoclubId = x.VideoclubId,
                NombreVideoclub = x.Nombre
            });
            return dtos;
        }

        public async Task<GetPeliculaDto?> GetByIdAsync(int id)
        {
            var pelicula = await _repository.GetByIdAsync(id);
            return new GetPeliculaDto
            {
                PeliculaId = pelicula.PeliculaId,
                Nombre = pelicula.Nombre,
                Director = pelicula.Director,
                FechaEstreno = pelicula.FechaEstreno,
                PrecioAlquiler = pelicula.PrecioAlquiler,
                VideoclubId = pelicula.VideoclubId,
                NombreVideoclub = pelicula.Nombre
            };
        }

        public async Task<GetPeliculaDto> CreateAsync(CreatePeliculaDto dto)
        {
            var pelicula = new Pelicula
            {
                Nombre = dto.Nombre,
                Director = dto.Director,
                FechaEstreno = dto.FechaEstreno,
                PrecioAlquiler = dto.PrecioAlquiler,
                VideoclubId = dto.VideoclubId
            };

            await _repository.AddAsync(pelicula);
            await _repository.SaveAsync();


            return new GetPeliculaDto
            {
                PeliculaId = pelicula.PeliculaId,
                Nombre = pelicula.Nombre,
                Director = pelicula.Director,
                FechaEstreno = pelicula.FechaEstreno,
                PrecioAlquiler = pelicula.PrecioAlquiler,
                VideoclubId = pelicula.VideoclubId,
                NombreVideoclub = pelicula.Nombre
            };
        }

        public async Task<GetPeliculaDto?> UpdateAsync(int id, UpdatePeliculaDto pelicula)
        {
            var db = await _repository.GetByIdAsync(id);
            if (db == null) return null;

            db.Nombre = pelicula.Nombre;
            db.Director = pelicula.Director;
            db.FechaEstreno = pelicula.FechaEstreno;
            db.PrecioAlquiler = pelicula.PrecioAlquiler;
            db.VideoclubId = pelicula.VideoclubId;

            _repository.Update(db);
            await _repository.SaveAsync();
            return new GetPeliculaDto
            {
                PeliculaId = db.PeliculaId,
                Nombre = db.Nombre,
                Director = db.Director,
                FechaEstreno = db.FechaEstreno,
                PrecioAlquiler = db.PrecioAlquiler,
                VideoclubId = db.VideoclubId,
                NombreVideoclub = db.Nombre
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var db = await _repository.GetByIdAsync(id);
            if (db == null) return false;

            _repository.Delete(db);
            await _repository.SaveAsync();
            return true;
        }
    }
}

