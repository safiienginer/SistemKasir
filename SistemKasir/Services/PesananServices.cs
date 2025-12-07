using TG.Blazor.IndexedDB;
using SistemKasir.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace SistemKasir.Services
{
    public class PesananServices
    {
        private readonly IndexedDBManager _dbManager;

        public PesananServices(IndexedDBManager dbManager)
        {
            _dbManager = dbManager;
        }

        public async Task<List<Pesanan>> GetAllPesananAsync()
        {
            try
            {
                var data = await _dbManager.GetRecords<Pesanan>("Pesanan");
                return data?.ToList() ?? new List<Pesanan>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetAllPesananAsync: {ex.Message}");
                return new List<Pesanan>();
            }
        }

        public async Task AddPesananAsync(Pesanan pesanan)
        {
            try
            {
                await _dbManager.AddRecord(new StoreRecord<Pesanan>
                {
                    Storename = "Pesanan",
                    Data = pesanan
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error AddPesananAsync: {ex.Message}");
            }
        }

        public async Task UpdatePesananAsync(Pesanan pesanan)
        {
            try
            {
                await _dbManager.UpdateRecord(new StoreRecord<Pesanan>
                {
                    Storename = "Pesanan",
                    Data = pesanan
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error UpdatePesananAsync: {ex.Message}");
            }
        }

        public async Task DeletePesananAsync(int pesananId)
        {
            try
            {
                await _dbManager.DeleteRecord("Pesanan", pesananId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error DeletePesananAsync: {ex.Message}");
            }
        }

        public async Task<Pesanan> GetPesananByIDAsync(int pesananId)
        {
            try
            {
                return await _dbManager.GetRecordById<int, Pesanan>("Pesanan", pesananId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetPesananByIDAsync: {ex.Message}");
                return null;
            }
        }
    }
}