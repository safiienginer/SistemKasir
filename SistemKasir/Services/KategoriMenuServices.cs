using TG.Blazor.IndexedDB;
using SistemKasir.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace SistemKasir.Services
{
    public class KategoriMenuServices
    {
        private readonly IndexedDBManager _dbManager;

        public KategoriMenuServices(IndexedDBManager dbManager)
        {
            _dbManager = dbManager;
        }

        public async Task<List<KategoriMenu>> GetAllKategoriAsync()
        {
            try
            {
                var data = await _dbManager.GetRecords<KategoriMenu>("KategoriMenu");
                return data?.ToList() ?? new List<KategoriMenu>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetAllKategoriAsync: {ex.Message}");
                return new List<KategoriMenu>();
            }
        }

        public async Task AddKategoriAsync(KategoriMenu kategori)
        {
            try
            {
                await _dbManager.AddRecord(new StoreRecord<KategoriMenu>
                {
                    Storename = "KategoriMenu",
                    Data = kategori
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error AddKategoriAsync: {ex.Message}");
            }
        }

        public async Task UpdateKategoriAsync(KategoriMenu kategori)
        {
            try
            {
                await _dbManager.UpdateRecord(new StoreRecord<KategoriMenu>
                {
                    Storename = "KategoriMenu",
                    Data = kategori
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error UpdateKategoriAsync: {ex.Message}");
            }
        }

        public async Task DeleteKategoriAsync(int kategoriId)
        {
            try
            {
                await _dbManager.DeleteRecord("KategoriMenu", kategoriId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error DeleteKategoriAsync: {ex.Message}");
            }
        }

        public async Task<KategoriMenu> GetKategoriByIDAsync(int kategoriId)
        {
            try
            {
                return await _dbManager.GetRecordById<int, KategoriMenu>("KategoriMenu", kategoriId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetKategoriByIDAsync: {ex.Message}");
                return null;
            }
        }
    }
}