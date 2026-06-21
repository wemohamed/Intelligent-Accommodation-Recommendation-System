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
    public class ContactInfoRepository : Repository<ContactInfo>, IContactInfoRepository
    {
        private readonly ApplicationDbContext _db;

        public ContactInfoRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(ContactInfo entity)
        {
            _db.ContactInfo.Update(entity);
        }
    }

}
