using TG.Blazor.IndexedDB;
using SistemKasir.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace SistemKasir.Services
{
    public class PelangganServices
    {
        private readonly IndexedDBManager _dbManager;

        public PelangganServices(IndexedDBManager dbManager)
        {
            _dbManager = dbManager;
        }

        public async Task<List<Pelanggan>> GetAllPelangganAsync()
        {
            try
            {
                var data = await _dbManager.GetRecords<Pelanggan>("Pelanggan");
                return data?.ToList() ?? new List<Pelanggan>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetAllPelangganAsync: {ex.Message}");
                return new List<Pelanggan>();
            }
        }

        public async Task AddPelangganAsync(Pelanggan pelanggan)
        {
            try
            {
                await _dbManager.AddRecord(new StoreRecord<Pelanggan>
                {
                    Storename = "Pelanggan",
                    Data = pelanggan
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error AddPelangganAsync: {ex.Message}");
            }
        }

        public async Task UpdatePelangganAsync(Pelanggan pelanggan)
        {
            try
            {
                await _dbManager.UpdateRecord(new StoreRecord<Pelanggan>
                {
                    Storename = "Pelanggan",
                    Data = pelanggan
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error UpdatePelangganAsync: {ex.Message}");
            }
        }

        public async Task DeletePelangganAsync(Pelanggan pelanggan)
        {
            try
            {
                await _dbManager.DeleteRecord("Pelanggan", pelanggan.PelangganID);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error DeletePelangganAsync: {ex.Message}");
            }
        }

        public async Task<Pelanggan> GetPelangganByIDAsync(int pelangganID)
        {
            try
            {
                return await _dbManager.GetRecordById<int, Pelanggan>("Pelanggan", pelangganID);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetPelangganByIDAsync: {ex.Message}");
                return null;
            }
        }
    }
}