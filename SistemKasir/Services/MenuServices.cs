using TG.Blazor.IndexedDB;
using SistemKasir.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace SistemKasir.Services
{
    public class MenuServices
    {
        private readonly IndexedDBManager _dbManager;

        public MenuServices(IndexedDBManager dbManager)
        {
            _dbManager = dbManager;
        }

        public async Task<List<Menu>> GetAllMenuAsync()
        {
            try
            {
                var data = await _dbManager.GetRecords<Menu>("Menu");
                return data?.ToList() ?? new List<Menu>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetAllMenuAsync: {ex.Message}");
                return new List<Menu>();
            }
        }

        public async Task AddMenuAsync(Menu menu)
        {
            try
            {
                await _dbManager.AddRecord(new StoreRecord<Menu>
                {
                    Storename = "Menu",
                    Data = menu
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error AddMenuAsync: {ex.Message}");
            }
        }

        public async Task UpdateMenuAsync(Menu menu)
        {
            try
            {
                await _dbManager.UpdateRecord(new StoreRecord<Menu>
                {
                    Storename = "Menu",
                    Data = menu
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error UpdateMenuAsync: {ex.Message}");
            }
        }

        public async Task DeleteMenuAsync(int menuId)
        {
            try
            {
                await _dbManager.DeleteRecord("Menu", menuId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error DeleteMenuAsync: {ex.Message}");
            }
        }

        public async Task<Menu> GetMenuByIDAsync(int menuId)
        {
            try
            {
                return await _dbManager.GetRecordById<int, Menu>("Menu", menuId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetMenuByIDAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Menu>> GetMenuByKategoriAsync(int kategoriId)
        {
            try
            {
                var allMenu = await GetAllMenuAsync();
                return allMenu.Where(m => m.kategori_id == kategoriId).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GetMenuByKategoriAsync: {ex.Message}");
                return new List<Menu>();
            }
        }
    }
}