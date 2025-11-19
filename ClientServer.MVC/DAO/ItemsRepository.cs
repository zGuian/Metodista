using ClientServer.MVC.Interfaces;
using ClientServer.MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientServer.MVC.DAO
{
    public class ItemsRepository(AppDbContext context) : IItemsRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<ResponseBase<Item[]>> GetAllItemsAsync(CancellationToken ct = default)
        {
            try
            {
                Item[] items = await _context.Items.ToArrayAsync(ct);
                return ResponseBase<Item[]>.Responses.HasSuccess(items);
            }
            catch (Exception ex)
            {
                return ResponseBase<Item[]>.Responses.HasError($"Houve um erro: {ex.Message}. \nEntre em contato com administrador.");
            }
        }

        public async Task<ResponseBase<Item>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            try
            {
                Item item = await _context.Items.FirstOrDefaultAsync(x => x.Id.Equals(id), ct)
                    ?? throw new Exception("NÃO ENCONTRADO NENHUM VALOR PARA O ID RECEBIDO");
                return ResponseBase<Item>.Responses.HasSuccess(item);
            }
            catch (Exception ex)
            {
                return ResponseBase<Item>.Responses.HasError($"Houve um erro: {ex.Message}. \nEntre em contato com administrador.");
            }
        }

        public async Task<ResponseBase<Item>> RegisterAsync(Item newItem, CancellationToken ct = default)
        {
            try
            {
                bool existsItem = await _context.Items.AnyAsync(i => i.Name.Equals(newItem.Name), ct);
                if (existsItem)
                {
                    throw new Exception("ITEM COM ESSE NOME JÁ CADASTRADO");
                }
                await _context.Items.AddAsync(newItem, ct);
                await _context.SaveChangesAsync(ct);
                return ResponseBase<Item>.Responses.HasSuccess(newItem, "Cadastrado com sucesso");
            }
            catch (Exception ex)
            {
                return ResponseBase<Item>.Responses.HasError($"Houve um erro: [{ex.Message}]. \nEntre em contato com administrador.");
            }
        }

        public async Task<ResponseBase<Item>> UpdateAsync(Item itemUpdated, CancellationToken ct = default)
        {
            try
            {
                Item item = await _context.Items.FirstOrDefaultAsync(x => x.Id.Equals(itemUpdated.Id), ct)
                    ?? throw new Exception("NÃO ENCONTRADO NENHUM VALOR PARA O ID RECEBIDO");
                _context.Entry(item).CurrentValues.SetValues(itemUpdated);
                await _context.SaveChangesAsync(ct);
                return ResponseBase<Item>.Responses.HasSuccess(itemUpdated);
            }
            catch (Exception ex)
            {
                return ResponseBase<Item>.Responses.HasError($"Houve um erro: {ex.Message}. Entre em contato com administrador.");
            }
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            try
            {
                Item item = await _context.Items.FirstOrDefaultAsync(x => x.Id.Equals(id), ct)
                    ?? throw new Exception();
                _context.Items.Remove(item);
                await _context.SaveChangesAsync(ct);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
