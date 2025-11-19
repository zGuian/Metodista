using ClientServer.MVC.Models;

namespace ClientServer.MVC.Interfaces
{
    public interface IItemsRepository
    {
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
        Task<ResponseBase<Item[]>> GetAllItemsAsync(CancellationToken ct = default);
        Task<ResponseBase<Item>> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ResponseBase<Item>> RegisterAsync(Item newItem, CancellationToken ct = default);
        Task<ResponseBase<Item>> UpdateAsync(Item itemUpdated, CancellationToken ct = default);
    }
}
