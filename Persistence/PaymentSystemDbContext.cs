using System;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

public class PaymentSystemDbContext(DbContextOptions options) : DbContext(options)
{
    public required DbSet<Card> Cards {get; set;}
}
