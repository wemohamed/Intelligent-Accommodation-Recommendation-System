using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Infrastructure.Repository
{
    public class SocialMediaRepository : Repository<SocialMedia>, ISocialMediaRepository
    {
        private readonly ApplicationDbContext _db;

        public SocialMediaRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(SocialMedia entity)
        {
            _db.SocialMedia.Update(entity);
        }
    }

}
