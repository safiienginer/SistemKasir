using TG.Blazor.IndexedDB;
using SistemKasir.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace SistemKasir.Services
{
    public class PembayaranServices
    {
        private readonly IndexedDBManager _dbManager;

        public PembayaranServices(IndexedDBManager dbManager)
        {
            _dbManager = dbManager;
        }

        public async Task<List<Pembayaran>> GetAllPembayaranAsync()
        {
            try
            {
                var data = await _dbManager.GetRecords<Pembayaran>("Pembayaran");
                return data?.ToList() ?? new List<Pembayaran>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetAllPembayaranAsync: {ex.Message}");
                return new List<Pembayaran>();
            }
        }

        public async Task AddPembayaranAsync(Pembayaran pembayaran)
        {
            try
            {
                await _dbManager.AddRecord(new StoreRecord<Pembayaran>
                {
                    Storename = "Pembayaran",
                    Data = pembayaran
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error AddPembayaranAsync: {ex.Message}");
            }
        }

        public async Task UpdatePembayaranAsync(Pembayaran pembayaran)
        {
            try
            {
                await _dbManager.UpdateRecord(new StoreRecord<Pembayaran>
                {
                    Storename = "Pembayaran",
                    Data = pembayaran
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error UpdatePembayaranAsync: {ex.Message}");
            }
        }

        public async Task DeletePembayaranAsync(int pembayaranId)
        {
            try
            {
                await _dbManager.DeleteRecord("Pembayaran", pembayaranId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error DeletePembayaranAsync: {ex.Message}");
            }
        }

        public async Task<Pembayaran> GetPembayaranByIDAsync(int pembayaranId)
        {
            try
            {
                return await _dbManager.GetRecordById<int, Pembayaran>("Pembayaran", pembayaranId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetPembayaranByIDAsync: {ex.Message}");
                return null;
            }
        }
    }
}