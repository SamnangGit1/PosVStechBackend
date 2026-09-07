using Eletronic_Api.Data;
using Eletronic_Api.Model;
using Eletronic_Api.Repository.Abastract;
using System;
using System.Linq; // Add this if not already present

namespace Eletronic_Api.Repository.Implementation
{
    public class ItemRepository : IItemRepository   
    {
        private readonly APIContext _context;
        private readonly Random _random = new Random(); 

        public ItemRepository(APIContext context)
        {
            _context = context;
        }
        public bool Add(Model.Product item)
        {
            try
            {
                // Generate barcode: ABC123456 (3 random letters + 6 random digits)
                string prefix = GenerateRandomLetters(3);
                int number = _random.Next(100000, 999999);
                item.BarcodeNumber = $"{prefix}{number}";

                _context.Products.Add(item);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private string GenerateRandomLetters(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            return new string(Enumerable.Range(0, length)
                .Select(_ => chars[_random.Next(chars.Length)])
                .ToArray());
        }
    }
}
