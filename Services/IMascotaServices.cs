using SistemaDecitas.DTOS;

namespace SistemaDecitas.Services
{
    public interface IMascotaServices
    {
        Task<List<MascotaDTO>> ObtenerTodasAsync();
        Task<MascotaDTO?> ObtenerPorIdAsync(int id);
        Task<MascotaDTO> CrearAsync(AggMascotaDTO dto);
        Task<bool> ActualizarAsync(int id, ActualizarMascotaDTO dto);
        Task<bool> EliminarAsync(int id);
    }
}
