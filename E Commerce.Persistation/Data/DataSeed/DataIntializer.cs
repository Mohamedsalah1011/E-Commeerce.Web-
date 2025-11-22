using E_Commerce.Domain.Enities;
using E_Commerce.Domain.Enities.ProductModule;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Persistation.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Persistation.Data.DataSeed
{
    public class DataIntializer : IDataIntializer
    {
        private readonly StoreDbContext _context;

        public DataIntializer(StoreDbContext dbcontext)
        {
            _context = dbcontext;
        }
        public void Initialize()
        {
            try
            {
                var HasPtoducts = _context.ProductTypes.Any();
                var HasBrands = _context.ProductBrands.Any();
                var HssTypes = _context.ProductTypes.Any();

                if (HasPtoducts && HasBrands && HssTypes) return;
                
                if (!HasBrands)
                {
                    SeedDataFromJson<ProductBrand, int>("brands.json", _context.ProductBrands);


                }
                if (!HssTypes)
                {
                    SeedDataFromJson<ProductType, int>("types.json", _context.ProductTypes);
                }
                _context.SaveChanges();

                if (!HasPtoducts)
                {
                    SeedDataFromJson<Product, int>("products.json", _context.Products);

                }
                _context.SaveChanges();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Data Seed is Faild {ex}"); ;
            }
        }


        private void SeedDataFromJson<T, Tkey>(string FileName, DbSet<T> dbset) where T : BaseEntity<Tkey>
        {
            //D:\API Project\E-Commeerce.Web Solution\E Commerce.Persistation\Data\DataSeed\JSONFiles\brands.json
            var FilePath = @"..\E Commerce.Persistation\Data\DataSeed\JSONFiles\" + FileName;
            if (!File.Exists(FilePath)) throw new FileNotFoundException($"File {FileName} Not Found ");

            try
            {
                using var DataStream = File.OpenRead(FilePath);

                var data = JsonSerializer.Deserialize<List<T>>(DataStream, new JsonSerializerOptions()
                { 
                   PropertyNameCaseInsensitive = true
                });
                
                if (data is not null)
                {
                    dbset.AddRange(data);
                }
                
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while Reading Json File : {ex}");
                return;
            }


        }

    }
}
