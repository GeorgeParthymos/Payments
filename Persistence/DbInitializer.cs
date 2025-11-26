using System;
using Domain;

namespace Persistence;

public class DbInitializer
{
    //We do not need to create a new instance of the class to make use of the SeedData method
    public static async Task SeedData(PaymentSystemDbContext context)            //
    {
        if(context.Cards.Any())
        {
            return ;                                             //Seed cards in the DB only if there are not already ones
        }

        var cards = new List<Card>
        {
            new()  
            {
                Id = "271c1cce-b674-481e-b722-834fcc4d6a69",
                ParticipantId = 105,
                CustomerId = 502,
                AccountId = 3367,
                PanToken = "token275",
                CardNumber = 5412234253732621,
                Status = 1,
                CreationDate = DateTime.Now.AddMonths(-10),
                ExpiryDate = DateTime.Now.AddYears(+4)
            },
            new()  
            {
                Id = "b701e77a-4a63-428b-ac13-42244fc5eabf",
                ParticipantId = 149,
                CustomerId = 564,
                AccountId = 3051,
                PanToken = null,
                CardNumber = 4997267431017114,
                Status = 1,
                CreationDate = DateTime.Now.AddMonths(-9),
                ExpiryDate = DateTime.Now.AddYears(+5)
            },
            new()  
            {
                Id = "f5e2a3a5-e071-422d-8d9b-dd409130ca80",
                ParticipantId = 140,
                CustomerId = 588,
                AccountId = 3275,
                PanToken = "token120",
                CardNumber = 346425240195190,
                Status = 0,
                CreationDate = DateTime.Now.AddMonths(-8),
                ExpiryDate = DateTime.Now.AddYears(+6)
            },
            new()  
            {
                Id = "235f6a2c-e7ba-4902-bf4e-3abbb0ff6891",
                ParticipantId = 128,
                CustomerId = 514,
                AccountId = 3451,
                PanToken = "token934",
                CardNumber = 4777173495281892,
                Status = 2,
                CreationDate = DateTime.Now.AddMonths(-7),
                ExpiryDate = DateTime.Now.AddYears(+7)
            },
            new()  
            {
                Id = "2b9f606e-c1ac-414b-a3c4-d2916545f63b",
                ParticipantId = 158,
                CustomerId = 533,
                AccountId = 3161,
                PanToken = "token960",
                CardNumber = 370444558063807,
                Status = 2,
                CreationDate = DateTime.Now.AddMonths(-6),
                ExpiryDate = DateTime.Now.AddYears(+8)
            },
            new()  
            {
                Id = "5cf09e33-7fc5-41c7-a072-56b93bd6ee1c",
                ParticipantId = 163,
                CustomerId = 502,
                AccountId = 3094,
                PanToken = "token846",
                CardNumber = 379070548564153,
                Status = 0,
                CreationDate = DateTime.Now.AddMonths(-5),
                ExpiryDate = DateTime.Now.AddYears(+9)
            },
            new()  
            {
                Id = "08c43498-38c1-4c81-90f6-469af1033ba0",
                ParticipantId = 168,
                CustomerId = 534,
                AccountId = 3529,
                PanToken ="token359",
                CardNumber = 5763125293286594,
                Status = 0,
                CreationDate = DateTime.Now.AddMonths(-4),
                ExpiryDate = DateTime.Now.AddYears(+10)
            },
            new()  
            {
                Id = "89ada19d-e77c-486d-92f1-07779182ceee",
                ParticipantId = 143,
                CustomerId = 514,
                AccountId = 3541,
                PanToken = null,
                CardNumber = 5531195076708366,
                Status = 0,
                CreationDate = DateTime.Now.AddMonths(-3),
                ExpiryDate = DateTime.Now.AddYears(+3)
            },
            new()  
            {
                Id ="b5bca235-71d9-4bd9-84e5-ea169e3281fb",
                ParticipantId = 100,
                CustomerId = 599,
                AccountId = 3765,
                PanToken = "token197",
                CardNumber = 4808076668750309,
                Status = 2,
                CreationDate = DateTime.Now.AddMonths(-2),
                ExpiryDate = DateTime.Now.AddYears(+4)
            },
            new()  
            {
                Id = "ffd0c894-4dd6-4b7b-ba0e-0a00b550cf42",
                ParticipantId = 149,
                CustomerId = 544,
                AccountId = 3383,
                PanToken = "token927",
                CardNumber = 341383790758836,
                Status = 2,
                CreationDate = DateTime.Now.AddMonths(-1),
                ExpiryDate = DateTime.Now.AddYears(+10)
            }
        };

        context.Cards.AddRange(cards);                                      //EF is tracking in memory that we have updated our entities

        await context.SaveChangesAsync();                                   //Add entities into the DB
    }
}
