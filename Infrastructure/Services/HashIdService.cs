using Application.Interfaces;
using HashidsNet;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services
{
    public class HashIdService : IHashIdService
    {
        private readonly Hashids _hashids;

        public HashIdService(IConfiguration config)
        {
            var salt = config["HashIds:Salt"] ?? "DiscountsApp-Secret-Salt-2026";

            var minHashLength = 11;

            _hashids = new Hashids(salt, minHashLength);
        }

        public string Encode(int id) => _hashids.Encode(id);

        public int Decode(string hash)
        {
            try
            {
                return _hashids.DecodeSingle(hash);
            }
            catch (NoResultException) 
            {
                //TODO
                throw;
            }
        }
    }
}
