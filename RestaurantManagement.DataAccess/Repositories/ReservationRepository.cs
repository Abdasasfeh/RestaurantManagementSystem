using System;
using System.Collections.Generic;
using System.Text;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.DataAccess.Context;
namespace RestaurantManagement.DataAccess.Repositories
{
    public class ReservationRepository
        : GenericRepository<Reservation>, IReservationRepository
    {
        public ReservationRepository(RestaurantDbContext context)
            : base(context)
        {
        }
    }
}
