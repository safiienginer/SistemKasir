using TG.Blazor.IndexedDB;
using SistemKasir.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace SistemKasir.Services
{
    public class DetailPesananServices
    {
        private readonly IndexedDBManager _dbManager;

        public DetailPesananServices(IndexedDBManager dbManager)
        {
            _dbManager = dbManager;
        }

        public async Task<List<DetailPesanan>> GetAllDetailPesananAsync()
        {
            try
            {
                var data = await _dbManager.GetRecords<DetailPesanan>("DetailPesanan");
                return data?.ToList() ?? new List<DetailPesanan>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetAllDetailPesananAsync: {ex.Message}");
                return new List<DetailPesanan>();
            }
        }

        public async Task AddDetailPesananAsync(DetailPesanan detail)
        {
            try
            {
                await _dbManager.AddRecord(new StoreRecord<DetailPesanan>
                {
                    Storename = "DetailPesanan",
                    Data = detail
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error AddDetailPesananAsync: {ex.Message}");
            }
        }

        public async Task UpdateDetailPesananAsync(DetailPesanan detail)
        {
            try
            {
                await _dbManager.UpdateRecord(new StoreRecord<DetailPesanan>
                {
                    Storename = "DetailPesanan",
                    Data = detail
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error UpdateDetailPesananAsync: {ex.Message}");
            }
        }

        public async Task DeleteDetailPesananAsync(int detailId)
        {
            try
            {
                await _dbManager.DeleteRecord("DetailPesanan", detailId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error DeleteDetailPesananAsync: {ex.Message}");
            }
        }

        public async Task<DetailPesanan> GetDetailPesananByIDAsync(int detailId)
        {
            try
            {
                return await _dbManager.GetRecordById<int, DetailPesanan>("DetailPesanan", detailId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetDetailPesananByIDAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<List<DetailPesanan>> GetDetailByPesananIDAsync(int pesananId)
        {
            try
            {
                var allDetails = await GetAllDetailPesananAsync();
                return allDetails.Where(d => d.Pesanan_id == pesananId).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetDetailByPesananIDAsync: {ex.Message}");
                return new List<DetailPesanan>();
            }
        }
    }
}